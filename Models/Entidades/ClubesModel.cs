namespace Gestion_clubs.Models.Entidades
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Gestion_clubs.Models.Entidades.Base;

    [Table("Clubes")]
    public class ClubesModel : BaseModel
    {
        [Required(ErrorMessage ="Cammpo Requerido")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage ="Cammpo Requerido")]
        public string? Deporte { get; set; }
        [Required(ErrorMessage ="Cammpo Requerido")]
        public string? Ubicacion { get; set; }
        [Required(ErrorMessage ="Cammpo Requerido")]
        public DateTime? Fecha_fundacion { get; set; }

    }
}
