using Gestion_clubs.Models.Entidades;
using Gestion_clubs.Models.Entidades.Base;
using Microsoft.EntityFrameworkCore;
namespace Gestion_clubs.Data

{
    public class DataDBContext : DbContext
    {
        public DataDBContext(DbContextOptions<DataDBContext> options) : base(options) { }

        public DbSet<ClubesModel> Clubes { get; set; }
        public DbSet<MiembrosModel> Miembros { get; set; }
        public DbSet<RegistrosModel> Registros { get; set; }

        // Nuevas entidades
        public DbSet<Entrenador> Entrenadores { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
    }
}

