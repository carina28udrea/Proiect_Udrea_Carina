using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Udrea_Carina.Data;
using Proiect_Udrea_Carina.Models;

namespace Proiect_Udrea_Carina.Controllers
{
    public class ProprietatiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProprietatiController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            
            var lista = await _context.Proprietati
                           .Include(p => p.Proprietar)
                           .ToListAsync() ?? new List<Proprietate>();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Adresa,Pret,Camere,ProprietarId")] Proprietate proprietate)
        {
            
            _context.Add(proprietate);
            await _context.SaveChangesAsync();

            
            return RedirectToAction(nameof(Index));
        }
    }
}
