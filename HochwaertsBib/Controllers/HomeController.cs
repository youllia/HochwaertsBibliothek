using HochwaertsBib.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HochwaertsBib.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HochwaertsBibDBContext _context;

        public HomeController(ILogger<HomeController> logger, HochwaertsBibDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //ViewData["Autoren"] = new SelectList(_context.Buchs, "Author", "Author");
            ViewData["Autoren"] = new SelectList(_context.VerleihObjekts.Include(vo => vo.Buch).Where(vo => vo.Zustand == Zustand.Verkaufbar).Select(vo => vo.Buch).GroupBy(b => b.Author).Select(g => g.First()), "Author", "Author");
            var hochwaertsBibDBContext = _context.VerleihObjekts.Where(vo => vo.Zustand == Zustand.Verkaufbar).Include(v => v.Buch);
            return View(await hochwaertsBibDBContext.ToListAsync());
        }

        public async Task<IActionResult> AutorPick(string autor)
        {
            //ViewData["Autoren"] = new SelectList(_context.Buchs, "Author", "Author");
            ViewData["Autoren"] = new SelectList(_context.VerleihObjekts.Include(vo => vo.Buch).Where(vo => vo.Zustand == Zustand.Verkaufbar).Select(vo => vo.Buch).GroupBy(b => b.Author).Select(g => g.First()), "Author", "Author");
            var sortList = await _context.VerleihObjekts.Include(vo => vo.Buch).Where(vo=>vo.Buch.Author.Contains(autor) && vo.Zustand == Zustand.Verkaufbar).ToListAsync();
            return View("Index",sortList);
        }
        public async Task<IActionResult> AutorSort()
        {
            //ViewData["Autoren"] = new SelectList(_context.Buchs, "Author", "Author");
            ViewData["Autoren"] = new SelectList(_context.VerleihObjekts.Include(vo => vo.Buch).Where(vo => vo.Zustand == Zustand.Verkaufbar).Select(vo => vo.Buch).GroupBy(b => b.Author).Select(g => g.First()), "Author", "Author");
            var sortList = await _context.VerleihObjekts.Where(vo=>vo.Zustand == Zustand.Verkaufbar).Include(vo => vo.Buch).OrderBy(vo => vo.Buch.Author).ToListAsync();
            return View("Index",sortList);
        }
        public async Task<IActionResult> TitelSort()
        {
            //ViewData["Autoren"] = new SelectList(_context.Buchs, "Author", "Author");
            ViewData["Autoren"] = new SelectList(_context.VerleihObjekts.Include(vo => vo.Buch).Where(vo => vo.Zustand == Zustand.Verkaufbar).Select(vo => vo.Buch).GroupBy(b => b.Author).Select(g => g.First()), "Author", "Author");
            var sortList = await _context.VerleihObjekts.Where(vo => vo.Zustand == Zustand.Verkaufbar).Include(vo => vo.Buch).OrderBy(vo => vo.Buch.Titel).ToListAsync();
            return View("Index",sortList);
        }
        public async Task<IActionResult> ErscheinungsjahrSort()
        {
            //ViewData["Autoren"] = new SelectList(_context.Buchs, "Author", "Author");
            ViewData["Autoren"] = new SelectList(_context.VerleihObjekts.Include(vo => vo.Buch).Where(vo => vo.Zustand == Zustand.Verkaufbar).Select(vo => vo.Buch).GroupBy(b => b.Author).Select(g => g.First()), "Author", "Author");
            var sortList = await _context.VerleihObjekts.Where(vo => vo.Zustand == Zustand.Verkaufbar).Include(vo => vo.Buch).OrderBy(vo => vo.Buch.Erscheinungsjahr).ToListAsync();
            return View("Index",sortList);
        }


        public async Task<IActionResult> Verkaufen(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var verleihObjekt = await _context.VerleihObjekts.FirstOrDefaultAsync(vo=>vo.ID==id);
            _context.VerleihObjekts.Remove(verleihObjekt);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
