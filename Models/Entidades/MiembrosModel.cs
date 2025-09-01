
namespace Gestion_clubs.Models.Entidades
{

    using Gestion_clubs.Models.Entidades;
    using Gestion_clubs.Models.Entidades.Base;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Miembros")]
    public class MiembrosModel : BaseModel
    {
        [Required(ErrorMessage = "Cammpo Requerido")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "Cammpo Requerido")]
        public string? Apellido { get; set; }
        [Required(ErrorMessage = "Cammpo Requerido")]
        [EmailAddress]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Cammpo Requerido")]
        public string? Telefono { get; set; }
    }
}