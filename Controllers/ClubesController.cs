using Gestion_clubs.Data;
using Gestion_clubs.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_clubs.Controllers
{
    public class ClubesController : Controller
    {
        private readonly DataDBContext _context;

        public ClubesController(DataDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var clubes = await _context.Clubes.ToListAsync();
            return View(clubes);
        }

        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nuevo(ClubesModel club)
        {
            if (ModelState.IsValid)
            {
                _context.Clubes.Add(club);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(club);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var club = await _context.Clubes.FindAsync(id);
            if (club == null) return NotFound();
            return View(club);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ClubesModel club)
        {
            if (id != club.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _context.Entry(club).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(club);
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var club = await _context.Clubes.FindAsync(id);
            if (club == null) return NotFound();
            return View(club);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var club = await _context.Clubes.FindAsync(id);
            if (club != null)
            {
                _context.Clubes.Remove(club);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
