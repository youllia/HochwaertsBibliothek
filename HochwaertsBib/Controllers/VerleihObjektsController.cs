using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HochwaertsBib.Models;

namespace HochwaertsBib.Controllers
{
    public class VerleihObjektsController : Controller
    {
        private readonly HochwaertsBibDBContext _context;

        public VerleihObjektsController(HochwaertsBibDBContext context)
        {
            _context = context;
        }

        // GET: VerleihObjekts
        public async Task<IActionResult> Index()
        {
            var hochwaertsBibDBContext = _context.VerleihObjekts.Include(v => v.Buch);
            return View(await hochwaertsBibDBContext.ToListAsync());
        }

        // GET: VerleihObjekts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verleihObjekt = await _context.VerleihObjekts
                .Include(v => v.Buch)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (verleihObjekt == null)
            {
                return NotFound();
            }

            return View(verleihObjekt);
        }

        // GET: VerleihObjekts/Create
        public IActionResult Create()
        {
            ViewData["BuchID"] = new SelectList(_context.Buchs, "ID", "ID");
            return View();
        }

        // POST: VerleihObjekts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,BuchID,Zustand,Beschädigungsgrad,Ausleihdatum")] VerleihObjekt verleihObjekt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(verleihObjekt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BuchID"] = new SelectList(_context.Buchs, "ID", "ID", verleihObjekt.BuchID);
            return View(verleihObjekt);
        }

        // GET: VerleihObjekts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verleihObjekt = await _context.VerleihObjekts.FindAsync(id);
            if (verleihObjekt == null)
            {
                return NotFound();
            }
            ViewData["BuchID"] = new SelectList(_context.Buchs, "ID", "ID", verleihObjekt.BuchID);
            return View(verleihObjekt);
        }

        // POST: VerleihObjekts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,BuchID,Zustand,Beschädigungsgrad,Ausleihdatum")] VerleihObjekt verleihObjekt)
        {
            if (id != verleihObjekt.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(verleihObjekt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VerleihObjektExists(verleihObjekt.ID))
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
            ViewData["BuchID"] = new SelectList(_context.Buchs, "ID", "ID", verleihObjekt.BuchID);
            return View(verleihObjekt);
        }

        // GET: VerleihObjekts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verleihObjekt = await _context.VerleihObjekts
                .Include(v => v.Buch)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (verleihObjekt == null)
            {
                return NotFound();
            }

            return View(verleihObjekt);
        }

        // POST: VerleihObjekts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var verleihObjekt = await _context.VerleihObjekts.FindAsync(id);
            if (verleihObjekt != null)
            {
                _context.VerleihObjekts.Remove(verleihObjekt);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VerleihObjektExists(int id)
        {
            return _context.VerleihObjekts.Any(e => e.ID == id);
        }
    }
}
