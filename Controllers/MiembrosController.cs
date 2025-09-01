using Gestion_clubs.Data;
using Gestion_clubs.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_clubs.Controllers
{
    public class MiembrosController : Controller
    {
        private readonly DataDBContext _context;

        public MiembrosController(DataDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var miembros = await _context.Miembros.ToListAsync();
            return View(miembros);
        }

        public IActionResult Crear()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(MiembrosModel miembro)
        {
            if (ModelState.IsValid)
            {
                _context.Miembros.Add(miembro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(miembro);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var miembro = await _context.Miembros.FindAsync(id);
            if (miembro == null) return NotFound();
            return View(miembro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, MiembrosModel miembro)
        {
            if (id != miembro.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _context.Entry(miembro).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(miembro);
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var miembro = await _context.Miembros.FindAsync(id);
            if (miembro == null) return NotFound();
            return View(miembro);
        }
        
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var miembro = await _context.Miembros.FindAsync(id);
            if (miembro != null)
            {
                _context.Miembros.Remove(miembro);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
