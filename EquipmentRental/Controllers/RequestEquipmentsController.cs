using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EquipmentRental.Data.Entities;
using EquipmentRental.Data.Persistence;

namespace EquipmentRental.Controllers
{
    public class RequestEquipmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RequestEquipmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RequestEquipments
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.RequestEquipment.Include(r => r.Equipment).Include(r => r.Request);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: RequestEquipments/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestEquipment = await _context.RequestEquipment
                .Include(r => r.Equipment)
                .Include(r => r.Request)
                .FirstOrDefaultAsync(m => m.RequestId == id);
            if (requestEquipment == null)
            {
                return NotFound();
            }

            return View(requestEquipment);
        }

        // GET: RequestEquipments/Create
        public IActionResult Create()
        {
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Description");
            ViewData["RequestId"] = new SelectList(_context.Requests, "Id", "Comment");
            return View();
        }

        // POST: RequestEquipments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Quantity,EquipmentId,RequestId")] RequestEquipment requestEquipment)
        {
            if (ModelState.IsValid)
            {
                requestEquipment.RequestId = Guid.NewGuid();
                _context.Add(requestEquipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Description", requestEquipment.EquipmentId);
            ViewData["RequestId"] = new SelectList(_context.Requests, "Id", "Comment", requestEquipment.RequestId);
            return View(requestEquipment);
        }

        // GET: RequestEquipments/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestEquipment = await _context.RequestEquipment.FindAsync(id);
            if (requestEquipment == null)
            {
                return NotFound();
            }
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Description", requestEquipment.EquipmentId);
            ViewData["RequestId"] = new SelectList(_context.Requests, "Id", "Comment", requestEquipment.RequestId);
            return View(requestEquipment);
        }

        // POST: RequestEquipments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Quantity,EquipmentId,RequestId")] RequestEquipment requestEquipment)
        {
            if (id != requestEquipment.RequestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(requestEquipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestEquipmentExists(requestEquipment.RequestId))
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
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Description", requestEquipment.EquipmentId);
            ViewData["RequestId"] = new SelectList(_context.Requests, "Id", "Comment", requestEquipment.RequestId);
            return View(requestEquipment);
        }

        // GET: RequestEquipments/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requestEquipment = await _context.RequestEquipment
                .Include(r => r.Equipment)
                .Include(r => r.Request)
                .FirstOrDefaultAsync(m => m.RequestId == id);
            if (requestEquipment == null)
            {
                return NotFound();
            }

            return View(requestEquipment);
        }

        // POST: RequestEquipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var requestEquipment = await _context.RequestEquipment.FindAsync(id);
            if (requestEquipment != null)
            {
                _context.RequestEquipment.Remove(requestEquipment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequestEquipmentExists(Guid id)
        {
            return _context.RequestEquipment.Any(e => e.RequestId == id);
        }
    }
}
