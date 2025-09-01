using Gestion_clubs.Data;
using Gestion_clubs.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace Gestion_clubs.Controllers
{
    public class RegistrosController : Controller
    {
        private readonly DataDBContext _context;

        public RegistrosController(DataDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var registros = await _context.Registros.ToListAsync();
            var registrosDynamic = new List<dynamic>();
            var registrosVM = new List<RegistrosModel>();

            foreach (var registro in registros)
            {
                var club = await _context.Clubes.FindAsync(registro.ClubId);
                var miembro = await _context.Miembros.FindAsync(registro.MiembroId);
                var entrenador = await _context.Entrenadores.FindAsync(registro.EntrenadorId); // NUEVO

                registrosDynamic.Add(new
                {
                    registro.Id,
                    MiembroNombre = miembro != null ? miembro.Nombre + " " + miembro.Apellido : "Miembro no encontrado",
                    ClubNombre = club != null ? club.Nombre : "Club no encontrado",
                    EntrenadorNombre = entrenador != null ? entrenador.Nombre : "Entrenador no encontrado", // NUEVO
                    registro.Fecha,
                    registro.Deporte
                });
            }

            return View(registrosDynamic);
        }
        //crear
        public async Task<IActionResult> Crear()
        {
            var miembros = await _context.Miembros.ToListAsync();
            var clubes = await _context.Clubes.ToListAsync();
            var entrenadores = await _context.Entrenadores.ToListAsync(); // NUEVO

            ViewBag.Miembros = new SelectList(miembros, "Id", "Nombre");
            ViewBag.Clubes = new SelectList(clubes, "Id", "Nombre");
            ViewBag.Entrenadores = new SelectList(entrenadores, "Id", "Nombre"); // NUEVO

            return View();
        }

        //metodo GET
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(RegistrosModel registro)
        {
            // Verifica que los datos recibidos no sean nulos
            Console.WriteLine($"MiembroId: {registro.MiembroId}, ClubId: {registro.ClubId}, EntrenadorId: {registro.EntrenadorId}");

            // Si el modelo no es válido, mostrar los errores de validación
            if (!ModelState.IsValid)
            {
                // Muestra los errores de validación en la consola
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage); // Muestra los errores de validación
                }

                // Si el modelo no es válido, recargar las listas para la vista
                var miembros = await _context.Miembros.ToListAsync();
                var clubes = await _context.Clubes.ToListAsync();
                var entrenadores = await _context.Entrenadores.ToListAsync(); // NUEVO

                ViewBag.Miembros = new SelectList(miembros, "Id", "Nombre", registro.MiembroId);
                ViewBag.Clubes = new SelectList(clubes, "Id", "Nombre", registro.ClubId);
                ViewBag.Entrenadores = new SelectList(entrenadores, "Id", "Nombre", registro.EntrenadorId); // NUEVO
                return View(registro);
            }

            registro.Fecha = DateTime.Now;

            _context.Registros.Add(registro);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Editar
        public async Task<IActionResult> Editar(int id)
        {
            var registro = await _context.Registros.FindAsync(id);
            if (registro == null) return NotFound();

            var miembros = await _context.Miembros.ToListAsync();
            var clubes = await _context.Clubes.ToListAsync();
            var entrenadores = await _context.Entrenadores.ToListAsync(); // NUEVO

            ViewBag.Miembros = new SelectList(miembros, "Id", "Nombre", registro.MiembroId);
            ViewBag.Clubes = new SelectList(clubes, "Id", "Nombre", registro.ClubId);
            ViewBag.Entrenadores = new SelectList(entrenadores, "Id", "Nombre", registro.EntrenadorId); // NUEVO
            return View(registro);
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, RegistrosModel registro)
        {
            if (id != registro.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(registro);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Registros.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
            }

            var miembros = await _context.Miembros.ToListAsync();
            var clubes = await _context.Clubes.ToListAsync();
            var entrenadores = await _context.Entrenadores.ToListAsync(); // NUEVO

            ViewBag.Miembros = new SelectList(miembros, "Id", "Nombre", registro.MiembroId);
            ViewBag.Clubes = new SelectList(clubes, "Id", "Nombre", registro.ClubId);
            ViewBag.Deporte = clubes.ToDictionary(p => p.Id, p => p.Deporte);
            ViewBag.Entrenadores = new SelectList(entrenadores, "Id", "Nombre", registro.EntrenadorId); // NUEVO

            return View(registro);
        }

        // Eliminar
        public async Task<IActionResult> Eliminar(int id)
        {
            var registro = await _context.Registros.FindAsync(id);
            if (registro == null) return NotFound();

            var miembro = await _context.Miembros.FindAsync(registro.MiembroId);
            var club = await _context.Clubes.FindAsync(registro.ClubId);
            var entrenador = await _context.Entrenadores.FindAsync(registro.EntrenadorId);

            var registroDetalle = new
            {
                registro.Id,
                MiembroNombre = miembro != null ? miembro.Nombre + " " + miembro.Apellido : "miembro no encontrado",
                ClubNombre = club != null ? club.Nombre : "club no encontrado",
                EntrenadorNombre = entrenador != null ? entrenador.Nombre : "entrenador no encontrado",
                registro.Fecha,
                registro.Deporte
            };

            return View(registroDetalle);
        }
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var registro = await _context.Registros.FindAsync(id);
            if (registro != null)
            {
                _context.Registros.Remove(registro);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

    }
}
