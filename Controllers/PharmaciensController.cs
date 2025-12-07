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
    public class PharmaciensController : Controller
    {
        private readonly E_SanteContext _context;
        //Classe qui permet la communication avec la base de données E_Sante via le contexte E_SanteContext
        public PharmaciensController(E_SanteContext context)
        {
            _context = context;
        }

        // GET: Pharmaciens
        public async Task<IActionResult> Index()
        {
            return View(await _context.Pharmacien.ToListAsync());
        }

        // GET: Pharmaciens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pharmacien = await _context.Pharmacien
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pharmacien == null)
            {
                return NotFound();
            }

            return View(pharmacien);
        }

        // GET: Pharmaciens/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Pharmaciens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Email,Telephone,PasswordHash,PasswordSalt")] Pharmacien pharmacien)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pharmacien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pharmacien);
        }

        // GET: Pharmaciens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pharmacien = await _context.Pharmacien.FindAsync(id);
            if (pharmacien == null)
            {
                return NotFound();
            }
            return View(pharmacien);
        }

        // POST: Pharmaciens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Email,Telephone,PasswordHash,PasswordSalt")] Pharmacien pharmacien)
        {
            if (id != pharmacien.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pharmacien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PharmacienExists(pharmacien.Id))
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
            return View(pharmacien);
        }

        // GET: Pharmaciens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pharmacien = await _context.Pharmacien
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pharmacien == null)
            {
                return NotFound();
            }

            return View(pharmacien);
        }

        // POST: Pharmaciens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pharmacien = await _context.Pharmacien.FindAsync(id);
            if (pharmacien != null)
            {
                _context.Pharmacien.Remove(pharmacien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PharmacienExists(int id)
        {
            return _context.Pharmacien.Any(e => e.Id == id);
        }
    }
}
