using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_Sante.Data;
using E_Sante.Models;

namespace E_Sante.Controllers
{
    public class OrdonnancesController : Controller
    {
        private readonly E_SanteContext _context;

        public OrdonnancesController(E_SanteContext context)
        {
            _context = context;
        }

        // GET: Ordonnances
        public async Task<IActionResult> Index()
        {
            var e_SanteContext = _context.Ordonnance.Include(o => o.Patient).Include(o => o.Pharmacien);
            return View(await e_SanteContext.ToListAsync());
        }

        // GET: Ordonnances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordonnance = await _context.Ordonnance
                .Include(o => o.Patient)
                .Include(o => o.Pharmacien)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordonnance == null)
            {
                return NotFound();
            }

            return View(ordonnance);
        }

        // GET: Ordonnances/Create
        public IActionResult Create()
        {
            ViewData["PatientId"] = new SelectList(_context.Patient, "Id", "Id");
            ViewData["PharmacienId"] = new SelectList(_context.Pharmacien, "Id", "Id");
            return View();
        }

        // POST: Ordonnances/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PatientId,PharmacienId,Date")] Ordonnance ordonnance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ordonnance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PatientId"] = new SelectList(_context.Patient, "Id", "Id", ordonnance.PatientId);
            ViewData["PharmacienId"] = new SelectList(_context.Pharmacien, "Id", "Id", ordonnance.PharmacienId);
            return View(ordonnance);
        }

        // GET: Ordonnances/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordonnance = await _context.Ordonnance.FindAsync(id);
            if (ordonnance == null)
            {
                return NotFound();
            }
            ViewData["PatientId"] = new SelectList(_context.Patient, "Id", "Id", ordonnance.PatientId);
            ViewData["PharmacienId"] = new SelectList(_context.Pharmacien, "Id", "Id", ordonnance.PharmacienId);
            return View(ordonnance);
        }

        // POST: Ordonnances/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,PharmacienId,Date")] Ordonnance ordonnance)
        {
            if (id != ordonnance.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordonnance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdonnanceExists(ordonnance.Id))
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
            ViewData["PatientId"] = new SelectList(_context.Patient, "Id", "Id", ordonnance.PatientId);
            ViewData["PharmacienId"] = new SelectList(_context.Pharmacien, "Id", "Id", ordonnance.PharmacienId);
            return View(ordonnance);
        }

        // GET: Ordonnances/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordonnance = await _context.Ordonnance
                .Include(o => o.Patient)
                .Include(o => o.Pharmacien)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordonnance == null)
            {
                return NotFound();
            }

            return View(ordonnance);
        }

        // POST: Ordonnances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ordonnance = await _context.Ordonnance.FindAsync(id);
            if (ordonnance != null)
            {
                _context.Ordonnance.Remove(ordonnance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrdonnanceExists(int id)
        {
            return _context.Ordonnance.Any(e => e.Id == id);
        }
    }
}
