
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
    public class InscripcionesController : Controller
    {
        private readonly DataDBContext _context;

        public InscripcionesController(DataDBContext context)
        {
            _context = context;
        }

        // GET: Inscripcions
        public async Task<IActionResult> Index()
        {
            var dataDBContext = _context.Inscripciones.Include(i => i.Club).Include(i => i.Miembro);
            return View(await dataDBContext.ToListAsync());
        }

        // GET: Inscripcions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcion = await _context.Inscripciones
                .Include(i => i.Club)
                .Include(i => i.Miembro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inscripcion == null)
            {
                return NotFound();
            }

            return View(inscripcion);
        }

        // GET: Inscripcions/Crear
        public IActionResult Create()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== MÉTODO CREATE GET EJECUTÁNDOSE ===");

                // Crear SelectLists con información más descriptiva
                var clubes = _context.Clubes.Select(c => new {
                    Id = c.Id,
                    DisplayText = $"{c.Deporte} - {c.Nombre}"
                }).ToList();

                var miembros = _context.Miembros.Select(m => new {
                    Id = m.Id,
                    DisplayText = $"{m.Nombre} {m.Apellido}"
                }).ToList();

                ViewData["ClubId"] = new SelectList(clubes, "Id", "DisplayText");
                ViewData["MiembroId"] = new SelectList(miembros, "Id", "DisplayText");

                System.Diagnostics.Debug.WriteLine($"Clubes cargados: {clubes.Count}");
                System.Diagnostics.Debug.WriteLine($"Miembros cargados: {miembros.Count}");

                return View("Crear");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en CREATE GET: {ex.Message}");
                throw;
            }
        }

        // POST: Inscripcions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MiembroId,ClubId,FechaInscripcion,Estado")] Inscripcion inscripcion)
        {
            try
            {
                // DEBUG: Siempre aparecerá este mensaje
                System.Diagnostics.Debug.WriteLine("=== MÉTODO CREATE POST EJECUTÁNDOSE ===");
                System.Diagnostics.Debug.WriteLine($"MiembroId: {inscripcion.MiembroId}");
                System.Diagnostics.Debug.WriteLine($"ClubId: {inscripcion.ClubId}");
                System.Diagnostics.Debug.WriteLine($"FechaInscripcion: {inscripcion.FechaInscripcion}");
                System.Diagnostics.Debug.WriteLine($"Estado: {inscripcion.Estado}");

                // Verificar que los datos no estén vacíos
                if (inscripcion.MiembroId <= 0)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: MiembroId no válido");
                    ModelState.AddModelError("MiembroId", "Selecciona un miembro");
                }

                if (inscripcion.ClubId <= 0)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: ClubId no válido");
                    ModelState.AddModelError("ClubId", "Selecciona un club");
                }

                if (string.IsNullOrEmpty(inscripcion.Estado))
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: Estado vacío");
                    ModelState.AddModelError("Estado", "El estado es requerido");
                }

                // Si hay errores, mostrar la vista con errores
                if (!ModelState.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine("=== MODEL STATE NO ES VÁLIDO ===");
                    foreach (var modelError in ModelState)
                    {
                        var key = modelError.Key;
                        var errors = modelError.Value.Errors;
                        foreach (var error in errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error en {key}: {error.ErrorMessage}");
                        }
                    }

                    // Recargar SelectLists
                    var clubes = _context.Clubes.Select(c => new {
                        Id = c.Id,
                        DisplayText = $"{c.Deporte} - {c.Nombre}"
                    }).ToList();

                    var miembros = _context.Miembros.Select(m => new {
                        Id = m.Id,
                        DisplayText = $"{m.Nombre} {m.Apellido}"
                    }).ToList();

                    ViewData["ClubId"] = new SelectList(clubes, "Id", "DisplayText", inscripcion.ClubId);
                    ViewData["MiembroId"] = new SelectList(miembros, "Id", "DisplayText", inscripcion.MiembroId);

                    return View("Crear", inscripcion);
                }

                System.Diagnostics.Debug.WriteLine("=== INTENTANDO GUARDAR EN BASE DE DATOS ===");

                // Intentar guardar en la base de datos
                _context.Add(inscripcion);
                await _context.SaveChangesAsync();

                System.Diagnostics.Debug.WriteLine("=== INSCRIPCIÓN GUARDADA EXITOSAMENTE ===");
                return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== ERROR GENERAL: {ex.Message} ===");
                System.Diagnostics.Debug.WriteLine($"=== INNER EXCEPTION: {ex.InnerException?.Message} ===");
                System.Diagnostics.Debug.WriteLine($"=== STACK TRACE: {ex.StackTrace} ===");

                // Recargar los SelectLists
                var clubes = _context.Clubes.Select(c => new {
                    Id = c.Id,
                    DisplayText = $"{c.Deporte} - {c.Nombre}"
                }).ToList();

                var miembros = _context.Miembros.Select(m => new {
                    Id = m.Id,
                    DisplayText = $"{m.Nombre} {m.Apellido}"
                }).ToList();

                ViewData["ClubId"] = new SelectList(clubes, "Id", "DisplayText", inscripcion.ClubId);
                ViewData["MiembroId"] = new SelectList(miembros, "Id", "DisplayText", inscripcion.MiembroId);

                // Agregar el error al ModelState para mostrarlo en la vista
                ModelState.AddModelError("", $"Error al guardar: {ex.Message}");

                return View("Crear", inscripcion);
            }
        }

        // GET: Inscripcions/Edit/5
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcion = await _context.Inscripciones.FindAsync(id);
            if (inscripcion == null)
            {
                return NotFound();
            }

            ViewData["ClubId"] = new SelectList(_context.Clubes.Select(c => new {
                Id = c.Id,
                DisplayText = $"{c.Deporte} - {c.Nombre}"
            }), "Id", "DisplayText", inscripcion.ClubId);

            ViewData["MiembroId"] = new SelectList(_context.Miembros.Select(m => new {
                Id = m.Id,
                DisplayText = $"{m.Nombre} {m.Apellido}"
            }), "Id", "DisplayText", inscripcion.MiembroId);

            return View(inscripcion);
        }

        // POST: Inscripcions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("Id,MiembroId,ClubId,FechaInscripcion,Estado")] Inscripcion inscripcion)
        {
            if (id != inscripcion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inscripcion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InscripcionExists(inscripcion.Id))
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

            ViewData["ClubId"] = new SelectList(_context.Clubes.Select(c => new {
                Id = c.Id,
                DisplayText = $"{c.Deporte} - {c.Nombre}"
            }), "Id", "DisplayText", inscripcion.ClubId);

            ViewData["MiembroId"] = new SelectList(_context.Miembros.Select(m => new {
                Id = m.Id,
                DisplayText = $"{m.Nombre} {m.Apellido}"
            }), "Id", "DisplayText", inscripcion.MiembroId);

            return View(inscripcion);
        }

        // GET: Inscripcions/Delete/5
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcion = await _context.Inscripciones
                .Include(i => i.Club)
                .Include(i => i.Miembro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inscripcion == null)
            {
                return NotFound();
            }

            return View(inscripcion);
        }

        // POST: Inscripcions/Delete/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inscripcion = await _context.Inscripciones.FindAsync(id);
            if (inscripcion != null)
            {
                _context.Inscripciones.Remove(inscripcion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InscripcionExists(int id)
        {
            return _context.Inscripciones.Any(e => e.Id == id);
        }
    }
}


