using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockProyecyoFinal.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [DataType(DataType.DateTime)]
        [Display (Name ="Fecha del Pedido")]
        public DateTime FechaPedido { get; set; } = DateTime.Now;

        [Display (Name ="Cliente")]
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        [Column(TypeName = "decimal(18, 2)")] 
        [Display(Name = "Total del Pedido")]
        public decimal TotalPedido { get; set; }

        [Display (Name = "Estado del pedido")]
        public EstadoPedido Estado {  get; set; } = EstadoPedido.Pendiente;

        public ICollection<DetallePedido>? Detalles { get; set; }

        public Pedido()
        {
            Detalles = new List<DetallePedido>();
        }
    }
}
