
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockProyecyoFinal.Models
{
    public enum TipoMovimiento
    {
        Entrada,
        Salida
    }

    public class MovimientoStock
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        public int Cantidad {  get; set; }
        public TipoMovimiento Tipo { get; set; }
        public DateTime FechaMovimiento { get; set; } = DateTime.Now;
        public string? Descripcion { get; set; }

    }
}
