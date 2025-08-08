using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StockProyecyoFinal.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public decimal Total { get; set; }

        public ICollection<DetalleVenta>? Detalles { get; set; }
        
        [Display(Name = "Activa")]
        public bool EstaActiva { get; set; } = true;
        public Venta()
        {
            
            Detalles = new List<DetalleVenta>(); 
        }

    }
}
