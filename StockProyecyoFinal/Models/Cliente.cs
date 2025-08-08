using System.ComponentModel.DataAnnotations;
namespace StockProyecyoFinal.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El telefono es obligatorio")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La direccion es obligatoria")]
        public string Direccion { get; set; }
        [Display (Name ="Activo")]
        public bool EstaActivo { get; set; } = true;
        public ICollection<Venta>? Ventas { get; set; }
    }
}
