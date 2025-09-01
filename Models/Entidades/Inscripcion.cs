
using Gestion_clubs.Models.Entidades.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Gestion_clubs.Models.Entidades.Base
{
    public class Inscripcion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Por favor selecciona un miembro")]
        public int? MiembroId { get; set; }

        [ForeignKey("MiembroId")]
        [BindNever] // Evita validación y binding automático
        public MiembrosModel? Miembro { get; set; }

        [Required(ErrorMessage = "Por favor selecciona un club")]
        public int? ClubId { get; set; }

        [ForeignKey("ClubId")]
        [BindNever] // Evita validación y binding automático
        public ClubesModel? Club { get; set; }

        [Required(ErrorMessage = "La fecha de inscripción es requerida")]
        public DateTime FechaInscripcion { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        public string Estado { get; set; }
    }
}


