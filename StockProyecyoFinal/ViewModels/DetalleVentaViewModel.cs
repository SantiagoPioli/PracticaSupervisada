using System.ComponentModel.DataAnnotations;

namespace StockProyecyoFinal.ViewModels
{
    public class DetalleVentaViewModel
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "El producto es requerido.")]
        [Display(Name = "Producto")]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario
        {
            get; set;
        }
        public decimal Subtotal { get; internal set; }
    }
}
