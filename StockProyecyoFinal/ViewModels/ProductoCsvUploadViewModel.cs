using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace StockProyecyoFinal.ViewModels
{
    public class ProductoCsvUploadViewModel
    {
        
        public IFormFile CsvFile { get; set; }
    }

    public class ProductoCsvRecord
    {
        public string? CodigoBarra { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock
        {
            get; set;
        }
    }

}
