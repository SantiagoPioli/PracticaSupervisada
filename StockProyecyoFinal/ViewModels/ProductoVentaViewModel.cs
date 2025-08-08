using System.ComponentModel.DataAnnotations;

namespace StockProyecyoFinal.ViewModels
{
    public class ProductoVentaViewModel
    {
        public int ProductoId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
        public int Cantidad { get; set; }
    }
}
