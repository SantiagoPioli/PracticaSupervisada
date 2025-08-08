using Microsoft.AspNetCore.Mvc.Rendering;
using StockProyecyoFinal.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace StockProyecyoFinal.Models
{
    public class VentaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha de la venta es requerida.")]
        [DataType(DataType.DateTime)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public decimal Total { get; set; }

        public List<DetalleVentaViewModel> Detalles { get; set; } = new List<DetalleVentaViewModel>();
        public List<DetalleVentaViewModel>? Items { get; set; }
    }

}
