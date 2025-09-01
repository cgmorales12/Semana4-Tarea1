
using Gestion_clubs.Models.Entidades.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestion_clubs.Models.Entidades
{
    [Table("Registros")]
    public class RegistrosModel : BaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El club es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un club válido")]
        public int ClubId { get; set; } // No nullable si es requerido

        [Required(ErrorMessage = "El miembro es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un miembro válido")]
        public int MiembroId { get; set; } // No nullable si es requerido

        [Required(ErrorMessage = "El entrenador es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un entrenador válido")]
        public int EntrenadorId { get; set; } // No nullable si es requerido

        public DateTime Fecha { get; set; }

        [StringLength(100, ErrorMessage = "El deporte no puede exceder los 100 caracteres")]
        public string? Deporte { get; set; }

        // Navigation Properties
        [ForeignKey("ClubId")]
        public virtual ClubesModel? Club { get; set; }

        [ForeignKey("MiembroId")]
        public virtual MiembrosModel? Miembro { get; set; }

        [ForeignKey("EntrenadorId")]
        public virtual Entrenador? Entrenador { get; set; }
    }
}
