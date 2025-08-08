using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockProyecyoFinal.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }
        public string? CodigoBarra { get; set; }
        [Display(Name = "Stock Mínimo")]
        public int StockMinimo { get; set; } = 5;

        [Display(Name = "Categoría")]
        public int? CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }

        [Display(Name = "Activo")] // Nueva propiedad para soft delete
        public bool EstaActivo { get; set; } = true;
        public ICollection<DetalleVenta>? DetallesVenta { get; set; }
        public Producto()
        {
            DetallesVenta = new List<DetalleVenta>(); // Inicializar la colección
        }
    }
}
