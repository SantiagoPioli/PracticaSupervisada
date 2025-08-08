using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockProyecyoFinal.Models
{
    public class DetallePedido
    {

        public int Id { get; set; }

        [Required]
        [Display(Name = "Pedido")]
        public int PedidoId { get; set; } 

        [ForeignKey("PedidoId")]
        public Pedido? Pedido { get; set; } 

        
        [Display(Name = "Fruta/Verdura")]
        public int? ProductoId { get; set; } 

        [ForeignKey("ProductoId")]
        public Producto? Producto { get; set; }

        [Display(Name = "Nombre de Artículo")]
        public string? NombreFrutaVerdura { get; set; } 

        [Required]
        [Range(0.001, (double)decimal.MaxValue, ErrorMessage = "La cantidad debe ser un número positivo y puede incluir decimales.")]
        [Display(Name = "Cantidad (Kg)")]
        public decimal CantidadKg { get; set; }

        [Required]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El precio debe ser un número positivo y puede incluir decimales.")]
        [Display(Name = "Precio Unitario (Kg)")]
        public decimal PrecioUnitarioKg { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] 
        [Display(Name = "Subtotal")]
        public decimal Subtotal { get; set; }
    }
}
