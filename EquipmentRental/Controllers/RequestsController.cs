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
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Requests
                .Include(r => r.User)
                .Include(r => r.RequestEquipment)
                .ThenInclude(re => re.Equipment);
            return View(await applicationDbContext.ToListAsync());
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
            // Validate that at least one equipment item is selected
            if (viewModel.EquipmentItems == null || !viewModel.EquipmentItems.Any())
            {
                ModelState.AddModelError("EquipmentItems", "Please select at least one equipment item");
                viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                return View(viewModel);
            }

            // Validate date range
            if (viewModel.EndDate <= viewModel.StartingDate)
            {
                ModelState.AddModelError("EndDate", "End date must be after starting date");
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
                        ModelState.AddModelError("", "Unable to determine current user");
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

                    // Add equipment items
                    foreach (var item in viewModel.EquipmentItems.Where(x => x.Quantity > 0))
                    {
                        // Verify equipment exists
                        var equipment = await _context.Equipment.FindAsync(item.EquipmentId);
                        if (equipment == null)
                        {
                            ModelState.AddModelError("EquipmentItems", "One or more selected equipment items were not found");
                            viewModel.AvailableEquipment = await _context.Equipment.ToListAsync();
                            return View(viewModel);
                        }

                        // Verify sufficient quantity
                        if (equipment.Quantity < item.Quantity)
                        {
                            ModelState.AddModelError("EquipmentItems", $"{equipment.Name} only has {equipment.Quantity} items available");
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
                    return RedirectToAction(nameof(Index));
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

        // GET: Requests/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.Requests
                .Include(r => r.RequestEquipment)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (request == null)
            {
                return NotFound();
            }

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

        // POST: Requests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,StartingDate,Date,Comment,Status,UserId")] Request request)
        {
            if (id != request.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(request);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestExists(request.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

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
                // Only allow deletion if status is OnHold
                if (request.Status != RequestStatus.OnHold)
                {
                    TempData["Error"] = "Only requests with 'On Hold' status can be deleted";
                    return RedirectToAction(nameof(Index));
                }

                _context.Requests.Remove(request);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Request deleted successfully";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool RequestExists(Guid id)
        {
            return _context.Requests.Any(e => e.Id == id);
        }

        /// <summary>
        /// Gets the Display name for RequestStatus enum value
        /// </summary>
        private string GetDisplayName(RequestStatus status)
        {
            return status switch
            {
                RequestStatus.OnHold => "On Hold",
                RequestStatus.Approved => "Approved",
                RequestStatus.InUse => "In Use",
                RequestStatus.Returned => "Returned",
                _ => status.ToString()
            };
        }
    }
}
