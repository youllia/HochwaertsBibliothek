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
    public class BuchsController : Controller
    {
        private readonly HochwaertsBibDBContext _context;

        public BuchsController(HochwaertsBibDBContext context)
        {
            _context = context;
        }

        //Buch zum Verleihobjekt machen
        public async Task<IActionResult> Registration(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var buch = await _context.Buchs.FirstOrDefaultAsync(m => m.ID == id);

            VerleihObjekt verleihObjekt = new VerleihObjekt();
            verleihObjekt.BuchID = buch.ID;
            verleihObjekt.Buch = buch;
            verleihObjekt.Zustand = Zustand.Verleihbar;
            verleihObjekt.Beschädigungsgrad = Beschädigungsgrad.Neu;
            _context.VerleihObjekts.Add(verleihObjekt);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Ausleihen(int? id)
        {
            if(id!=null)
            {
                var verleihObjekt = _context.VerleihObjekts.First(vo => vo.ID == id);
                verleihObjekt.Zustand = Zustand.Verliehen;
                verleihObjekt.Ausleihdatum=DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return View(await _context.VerleihObjekts.Where(vo=>vo.Zustand==Zustand.Verleihbar).Include(vo=>vo.Buch).ToListAsync());
        }

        public async Task<IActionResult> Zurückgeben(int? id)
        {
            if(id!=null)
            {
                var verleihObjekt=_context.VerleihObjekts.First(vo => vo.ID == id);
                verleihObjekt.Zustand= Zustand.Überprüfung;
                verleihObjekt.Ausleihdatum = null;
                await _context.SaveChangesAsync();
            }
            return View(await _context.VerleihObjekts.Where(vo=>vo.Zustand==Zustand.Verliehen||vo.Zustand==Zustand.Verschollen).Include(vo=>vo.Buch).ToListAsync());
        }

        public async Task<IActionResult> Abmahnen(int? id)
        {
            if (id != null)
            {
                VerleihObjekt verleihObjekt= await _context.VerleihObjekts.FirstAsync(vo=>vo.ID==id);

                DateTime mahndatum = Convert.ToDateTime( verleihObjekt.Ausleihdatum);
                if((mahndatum=mahndatum.AddDays(30)) < DateTime.Now && !verleihObjekt.Mahung1)
                {
                    verleihObjekt.Mahung1=true;
                }
                else if ((mahndatum = mahndatum.AddDays(30)) < DateTime.Now && !verleihObjekt.Mahung2)
                {
                    verleihObjekt.Mahung2 = true;
                }
                else if ((mahndatum = mahndatum.AddDays(30)) < DateTime.Now && !verleihObjekt.Mahung3)
                {
                    verleihObjekt.Mahung3 = true;
                    verleihObjekt.Zustand = Zustand.Verschollen;
                }

                await _context.SaveChangesAsync();
            }
            return View("Zurückgeben",await _context.VerleihObjekts.Where(vo => vo.Zustand == Zustand.Verliehen || vo.Zustand == Zustand.Verschollen).Include(vo => vo.Buch).ToListAsync());
        }

        public async Task<IActionResult> Abschreiben(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var verleihObjekt = await _context.VerleihObjekts.FirstOrDefaultAsync(vo => vo.ID == id);
            _context.VerleihObjekts.Remove(verleihObjekt);
            await _context.SaveChangesAsync();

            return View("Zurückgeben", await _context.VerleihObjekts.Where(vo => vo.Zustand == Zustand.Verliehen || vo.Zustand == Zustand.Verschollen).Include(vo => vo.Buch).ToListAsync());
        }

        public async Task<IActionResult> Überprüfung()
        {
            return View(await _context.VerleihObjekts.Where(vo=>vo.Zustand==Zustand.Überprüfung).Include(vo => vo.Buch).ToListAsync());
        }

        public async Task<IActionResult> ÜberprüfungEdit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vo = await _context.VerleihObjekts.FindAsync(id);
            if (vo == null)
            {
                return NotFound();
            }
            vo.Buch = await _context.Buchs.FirstAsync(b=>b.ID==vo.BuchID);
            return View(vo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ÜberprüfungEdit(int id, [Bind("ID,BuchID,Zustand,Beschädigungsgrad,Ausleihdatum")] VerleihObjekt vo)
        {
            if (id != vo.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if(vo.Beschädigungsgrad==Beschädigungsgrad.Verkaufbar)
                    {
                        vo.Zustand=Zustand.Verkaufbar;
                    }
                    else
                    {
                        vo.Zustand = Zustand.Verleihbar;
                    }
                    _context.Update(vo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VerleihObjektExists(vo.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Überprüfung));
            }
            return View(vo);
        }

        // GET: Buchs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Buchs.ToListAsync());
        }

        // GET: Buchs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buch = await _context.Buchs
                .FirstOrDefaultAsync(m => m.ID == id);
            if (buch == null)
            {
                return NotFound();
            }

            return View(buch);
        }

        // GET: Buchs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Buchs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Titel,Author,Klappentext,ISBN,Erscheinungsjahr,Inhalt")] Buch buch)
        {
            if (ModelState.IsValid)
            {
                _context.Add(buch);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(buch);
        }

        // GET: Buchs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buch = await _context.Buchs.FindAsync(id);
            if (buch == null)
            {
                return NotFound();
            }
            return View(buch);
        }

        // POST: Buchs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Titel,Author,Klappentext,ISBN,Erscheinungsjahr,Inhalt")] Buch buch)
        {
            if (id != buch.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(buch);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BuchExists(buch.ID))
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
            return View(buch);
        }

        // GET: Buchs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buch = await _context.Buchs
                .FirstOrDefaultAsync(m => m.ID == id);

            if (buch == null)
            {
                return NotFound();
            }

            //if (null != _context.VerleihObjekts.FirstAsync(vo => vo.BuchID == buch.ID))
            if (_context.VerleihObjekts.Select(vo=>vo.BuchID).Contains(buch.ID))
            {
                ViewData["CanDelete"] = false;
            }
            else
            {
                ViewData["CanDelete"] = true;
            }

            return View(buch);
        }

        // POST: Buchs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var buch = await _context.Buchs.FindAsync(id);
            if (buch != null)
            {
                _context.Buchs.Remove(buch);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BuchExists(int id)
        {
            return _context.Buchs.Any(e => e.ID == id);
        }
        private bool VerleihObjektExists(int id)
        {
            return _context.VerleihObjekts.Any(e => e.ID == id);
        }
    }
}
