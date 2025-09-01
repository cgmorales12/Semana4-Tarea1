using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Gestion_clubs.Data;
using Gestion_clubs.Models.Entidades.Base;

namespace Gestion_clubs.Controllers
{
    public class EntrenadoresController : Controller
    {
        private readonly DataDBContext _context;

        public EntrenadoresController(DataDBContext context)
        {
            _context = context;
        }

        // GET: Entrenadores
        public async Task<IActionResult> Index()
        {
            return View(await _context.Entrenadores.ToListAsync());
        }

        // GET: Entrenadores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entrenador = await _context.Entrenadores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (entrenador == null)
            {
                return NotFound();
            }

            return View(entrenador);
        }

        // GET: Entrenadores/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Entrenadores/Crear
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Especialidad,Email,Telefono")] Entrenador entrenador)
        {
            if (ModelState.IsValid)
            {
                _context.Add(entrenador);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(entrenador);
        }

        // GET: Entrenadores/Editar/5
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entrenador = await _context.Entrenadores.FindAsync(id);
            if (entrenador == null)
            {
                return NotFound();
            }
            return View(entrenador);
        }

        // POST: Entrenadores/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Especialidad,Email,Telefono")] Entrenador entrenador)
        {
            if (id != entrenador.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(entrenador);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EntrenadorExists(entrenador.Id))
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
            return View(entrenador);
        }

        // GET: Entrenadores/Eliminar/5
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entrenador = await _context.Entrenadores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (entrenador == null)
            {
                return NotFound();
            }

            return View(entrenador);
        }

        // POST: Entrenadores/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entrenador = await _context.Entrenadores.FindAsync(id);
            if (entrenador != null)
            {
                _context.Entrenadores.Remove(entrenador);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EntrenadorExists(int id)
        {
            return _context.Entrenadores.Any(e => e.Id == id);
        }
    }
}
