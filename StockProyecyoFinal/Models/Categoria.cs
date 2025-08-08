using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StockProyecyoFinal.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Activa")] 
        public bool EstaActiva { get; set; } = true;
        public ICollection<Producto>? Productos { get; set; }

    }
}
