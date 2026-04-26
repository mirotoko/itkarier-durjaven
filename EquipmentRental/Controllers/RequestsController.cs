using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EquipmentRental.Data.Entities;
using EquipmentRental.Data.Persistence;
using EquipmentRental.Models;
using EquipmentRental.Data.Enums;
using Microsoft.AspNetCore.Authorization;

namespace EquipmentRental.Controllers
{
    [Authorize]
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Requests
        // Admin sees all requests; regular users are redirected to MyRequests
        public async Task<IActionResult> Index()
        {
            if (!User.IsInRole("Admin"))
            {
                return RedirectToAction(nameof(MyRequests));
            }

            var requests = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment)
                .ToListAsync();

            return View(requests);
        }

        // GET: Requests/MyRequests
        // Shows only the currently logged-in user's own requests
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var parsedUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            var myRequests = await _context.Requests
                .Where(r => r.UserId == parsedUserId)
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment)
                .OrderByDescending(r => r.StartingDate)
                .ToListAsync();

            return View(myRequests);
        }

        // GET: Requests/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        // GET: Requests/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateRequestViewModel
            {
                AvailableEquipment = await _context.Equipment.ToListAsync()
            };
            return View(viewModel);
        }

        // POST: Requests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRequestViewModel viewModel)
        {
            // Validate that at least one equipment item with quantity > 0 is selected
            if (viewModel.EquipmentItems == null || !viewModel.EquipmentItems.Any(x => x.Quantity > 0))
            {
                ModelState.AddModelError("EquipmentItems", "Please select at least one equipment item.");
                viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                return View(viewModel);
            }

            // Validate date range
            if (viewModel.EndDate <= viewModel.StartingDate)
            {
                ModelState.AddModelError("EndDate", "End date must be after starting date.");
                viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                return View(viewModel);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var parsedUserId))
                    {
                        ModelState.AddModelError("", "Unable to determine current user.");
                        viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                        return View(viewModel);
                    }

                    var request = new Request
                    {
                        Id = Guid.NewGuid(),
                        StartingDate = viewModel.StartingDate,
                        Date = viewModel.EndDate,
                        Comment = viewModel.Comment,
                        Status = RequestStatus.OnHold,
                        UserId = parsedUserId,
                        RequestEquipment = new List<RequestEquipment>()
                    };

                    foreach (var item in viewModel.EquipmentItems.Where(x => x.Quantity > 0))
                    {
                        var equipment = await _context.Equipment.FindAsync(item.EquipmentId);
                        if (equipment == null)
                        {
                            ModelState.AddModelError("EquipmentItems", "One or more selected equipment items were not found.");
                            viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                            return View(viewModel);
                        }

                        if (equipment.Quantity < item.Quantity)
                        {
                            ModelState.AddModelError("EquipmentItems", $"'{equipment.Name}' only has {equipment.Quantity} units available.");
                            viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                            return View(viewModel);
                        }

                        request.RequestEquipment.Add(new RequestEquipment
                        {
                            EquipmentId = item.EquipmentId,
                            Quantity = item.Quantity
                        });
                    }

                    _context.Add(request);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(MyRequests));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while creating the request: " + ex.Message);
                    viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                    return View(viewModel);
                }
            }

            viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
            return View(viewModel);
        }

        // GET: Requests/ChangeStatus/5
        // Admin-only page to change request status
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangeStatus(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            // Build the status dropdown for the view
            ViewData["StatusList"] = Enum.GetValues(typeof(RequestStatus))
                .Cast<RequestStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = GetDisplayName(s),
                    Selected = (s == request.Status)
                })
                .ToList();

            return View(request);
        }

        // POST: Requests/ChangeStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangeStatus(Guid id, string newStatus)
        {
            // Load the request together with its equipment items so that quantities can be adjusted
            var request = await _context.Requests
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            // Validate that the submitted value is a valid enum member
            if (!Enum.TryParse<RequestStatus>(newStatus, out var parsedStatus))
            {
                ModelState.AddModelError("", "Invalid status value.");
                return RedirectToAction(nameof(ChangeStatus), new { id });
            }

            var previousStatus = request.Status;

            // --- Quantity adjustment logic ---
            // Transition TO InUse: deduct the requested quantities from available stock
            if (parsedStatus == RequestStatus.Approved && previousStatus != RequestStatus.Approved)
            {
                foreach (var item in request.RequestEquipment)
                {
                    if (item.Equipment != null)
                    {
                        item.Equipment.Quantity -= item.Quantity;

                        // Clamp to 0 to avoid negative stock
                        if (item.Equipment.Quantity < 0)
                        {
                            item.Equipment.Quantity = 0;
                        }
                    }
                }
            }

            request.Status = parsedStatus;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Request status updated to '{GetDisplayName(parsedStatus)}'.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Requests/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            // Regular users can only delete their own OnHold requests
            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (request.UserId.ToString() != userId || request.Status != RequestStatus.OnHold)
                {
                    TempData["Error"] = "You can only delete your own requests that are still 'On Hold'.";
                    return RedirectToAction(nameof(MyRequests));
                }
            }

            return View(request);
        }

        // POST: Requests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var request = await _context.Requests
                .Include(r => r.RequestEquipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request != null)
            {
                // Regular users: enforce ownership and OnHold restriction
                if (!User.IsInRole("Admin"))
                {
                    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    if (request.UserId.ToString() != userId || request.Status != RequestStatus.OnHold)
                    {
                        TempData["Error"] = "You can only delete your own requests that are still 'On Hold'.";
                        return RedirectToAction(nameof(MyRequests));
                    }
                }

                _context.Requests.Remove(request);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Request deleted successfully.";
            }

            return User.IsInRole("Admin")
                ? RedirectToAction(nameof(Index))
                : RedirectToAction(nameof(MyRequests));
        }

        private bool RequestExists(Guid id)
        {
            return _context.Requests.Any(e => e.Id == id);
        }

        // Returns a human-readable display name for each RequestStatus value.
        private string GetDisplayName(RequestStatus status)
        {
            return status switch
            {
                RequestStatus.OnHold => "On Hold",
                RequestStatus.Approved => "Approved",
                RequestStatus.Cancelled => "Cancelled",
                _ => status.ToString()
            };
        }
    }
}