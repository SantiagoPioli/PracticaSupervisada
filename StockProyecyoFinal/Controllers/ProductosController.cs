using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProyecyoFinal.Models;
using System.IO;
using CsvHelper;
using System.Globalization;
using StockProyecyoFinal.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using X.PagedList;
using X.PagedList.Mvc.Core;
using Microsoft.AspNetCore.Authorization;


namespace StockProyecyoFinal.Controllers
{
    
    public class ProductosController : Controller
    {
        private readonly AppDBcontexto _context;

        public ProductosController(AppDBcontexto context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet] // Es una solicitud GET
        public async Task<IActionResult> GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return Json(null); 
            }

            var product = await _context.Productos
                                        .FirstOrDefaultAsync(p => p.CodigoBarra == barcode);

            if (product == null)
            {
                return Json(null); 
            }

          
            return Json(new
            {
                id = product.Id,
                nombre = product.Nombre,
                descripcion = product.Descripcion,
                precio = product.Precio,
                stock = product.Stock,
                codigoBarra = product.CodigoBarra
            });
        }
        [HttpGet] 
        public async Task<IActionResult> GetProductsByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return Json(null); 
            }

            var product = await _context.Productos
                                        .FirstOrDefaultAsync(p => p.CodigoBarra == barcode);

            if (product == null)
            {
                return Json(null); 
            }

          
            return Json(new
            {
                id = product.Id,
                nombre = product.Nombre,
                descripcion = product.Descripcion,
                precio = product.Precio,
                stock = product.Stock,
                codigoBarra = product.CodigoBarra
            });
        }

        [Authorize]
        // GET: Productos/UploadCsv
        public IActionResult UploadCsv()
        {
            return View();
        }
        [Authorize]
        // POST: Productos/UploadCsv
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadCsv(ProductoCsvUploadViewModel model)
        {
            if (model.CsvFile == null || model.CsvFile.Length == 0)
            {
                ModelState.AddModelError("CsvFile", "No se ha seleccionado ningún archivo.");
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var productosCargados = new List<Producto>();
            var errores = new List<string>();
            int filaNumero = 1; 

            try
            {
                using (var reader = new StreamReader(model.CsvFile.OpenReadStream()))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    
                    csv.Context.RegisterClassMap<ProductoCsvRecordMap>(); 

                    var records = csv.GetRecords<ProductoCsvRecord>().ToList();

                    foreach (var record in records)
                    {
                        filaNumero++; 
                        if (string.IsNullOrWhiteSpace(record.Nombre))
                        {
                            errores.Add($"Fila {filaNumero}: El nombre es obligatorio.");
                            continue;
                        }
                        
                        if (record.Precio <= 0)
                        {
                            errores.Add($"Fila {filaNumero}: El precio debe ser mayor a cero.");
                            continue;
                        }
                        if (record.Stock < 0)
                        {
                            errores.Add($"Fila {filaNumero}: El stock no puede ser negativo.");
                            continue;
                        }

                     
                        Producto existingProduct = null;
                        if (!string.IsNullOrWhiteSpace(record.CodigoBarra))
                        {
                            existingProduct = await _context.Productos.FirstOrDefaultAsync(p => p.CodigoBarra == record.CodigoBarra);
                        }
                        // Si no se encontró por código de barras, y quieres, puedes buscar por nombre exacto
                        // else if (!string.IsNullOrWhiteSpace(record.Nombre))
                        // {
                        //    existingProduct = await _context.Productos.FirstOrDefaultAsync(p => p.Nombre == record.Nombre);
                        // }


                        if (existingProduct != null)
                        {
                            
                            existingProduct.Nombre = record.Nombre;
                            existingProduct.Descripcion = record.Descripcion;
                            existingProduct.Precio = record.Precio;
                            existingProduct.Stock = record.Stock; 
                            
                            _context.Update(existingProduct);
                            productosCargados.Add(existingProduct); 
                        }
                        else
                        {
                            // Crear nuevo producto
                            var newProduct = new Producto
                            {
                                CodigoBarra = record.CodigoBarra,
                                Nombre = record.Nombre,
                                Descripcion = record.Descripcion,
                                Precio = record.Precio,
                                Stock = record.Stock
                            };
                            _context.Add(newProduct);
                            productosCargados.Add(newProduct); 
                        }
                    }

                   
                    await _context.SaveChangesAsync();

                    if (errores.Any())
                    {
                        
                        TempData["Mensaje"] = $"¡Carga CSV finalizada con advertencias! Se procesaron {productosCargados.Count} productos. Se encontraron {errores.Count} errores/advertencias:";
                        foreach (var error in errores)
                        {
                            ModelState.AddModelError("", error);
                        }
                        return View(model); 
                    }
                    else
                    {
                        TempData["Mensaje"] = $"¡Carga CSV exitosa! Se procesaron {productosCargados.Count} productos.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (CsvHelper.MissingFieldException ex)
            {
                ModelState.AddModelError("", $"Error en el formato del CSV: Faltan columnas. Asegúrate de que los encabezados coincidan (CodigoBarra,Nombre,Descripcion,Precio,Stock). Error: {ex.Message}");
                return View(model);
            }
            catch (CsvHelper.TypeConversionException ex)
            {
                ModelState.AddModelError("", $"Error de conversión de datos en el CSV en la fila {filaNumero}. Asegúrate de que 'Precio' y 'Stock' sean números válidos. Error: {ex.Message}");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ocurrió un error inesperado durante la carga del CSV: {ex.Message}");
                return View(model);
            }
        }


        // GET: Productos
        public async Task<IActionResult> Index(string searchStringNombre, int? categoriaId, int? pageNumber,  bool showInactive = false)
        {

            ViewData["ShowInactive"] = showInactive;

            var productos = from p in _context.Productos
           
                            select p;

            if (showInactive)
            {
                productos = productos.Where(p => p.EstaActivo == false);
            }
            else
            {
                productos = productos.Where(p => p.EstaActivo == true);
            }

            // Aplicar filtros
            if (!string.IsNullOrEmpty(searchStringNombre))
            {
                productos = productos.Where(p => p.Nombre.Contains(searchStringNombre));
            }
            if (categoriaId.HasValue && categoriaId.Value > 0) 
            {
                productos = productos.Where(p => p.CategoriaId == categoriaId.Value);
            }

            ViewData["CategoriaId"] = new SelectList(await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre");   

            //Paginacion
            int pageSize = 10;
            int currentPage = pageNumber ?? 1;

            var totalItems = await productos.CountAsync();

            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (currentPage > totalPages && totalPages > 0)
            {
                currentPage = totalPages;
            }
            else if (totalPages == 0 && currentPage != 1) 
            {
                currentPage = 1;
            }

            var productosPagina = await productos
                                  .OrderBy(p => p.Nombre) 
                                  .Skip((currentPage - 1) * pageSize)  
                                  .Take(pageSize) 
                                  .ToListAsync();



            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages;
            ViewData["PageSize"] = pageSize;
           


            return View(productosPagina); 



        }
        [Authorize]
        // GET: Productos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (producto == null  || !producto.EstaActivo)
            {
                return NotFound();
            }

            return View(producto);
        }
        [Authorize]
        // GET: Productos/Create
        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.EstaActiva == true).OrderBy(c => c.Nombre), "Id", "Nombre");
            return View();
        }
        [Authorize]
        // POST: Productos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Precio,Stock,CategoriaId")] Producto producto)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(producto.CodigoBarra) && _context.Productos.Any(p => p.CodigoBarra == producto.CodigoBarra && p.Id != producto.Id))
                {
                    ModelState.AddModelError("CodigoBarra", "Ya existe un producto con este código de barras.");
                    return View(producto);
                }

                ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.EstaActiva == true).OrderBy(c => c.Nombre), "Id", "Nombre", producto.CategoriaId);
                producto.EstaActivo = true;
                _context.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }
        [Authorize]
        // GET: Productos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null || !producto.EstaActivo)
            {
                return NotFound();
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.EstaActiva == true).OrderBy(c => c.Nombre), "Id", "Nombre", producto.CategoriaId);
            return View(producto);
            
            
        }
        [Authorize]
        // POST: Productos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Precio,Stock,CategoriaId,EstaActivo")] Producto producto)
        {
            if (id != producto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProducto = await _context.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                    if (existingProducto == null || !existingProducto.EstaActivo)
                    {
                        return NotFound(); 
                    }
                    producto.EstaActivo = existingProducto.EstaActivo; 
                    if (!string.IsNullOrWhiteSpace(producto.CodigoBarra) && _context.Productos.Any(p => p.CodigoBarra == producto.CodigoBarra && p.Id != producto.Id))
                    {
                        ModelState.AddModelError("CodigoBarra", "Ya existe un producto con este código de barras.");
                        return View(producto);
                    }

                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(producto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.EstaActiva == true).OrderBy(c => c.Nombre), "Id", "Nombre", producto.CategoriaId);
            return View(producto);
        }
        [Authorize]
        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (producto == null || !producto.EstaActivo)
            {
                return NotFound();
            }

            return View(producto);
        }
        [Authorize]
        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            producto.EstaActivo = false;
            _context.Update(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> StockBajo()
        {
            int umbralFijoStockBajo = 5;
            
            var productosBajosStock = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Stock < 5 && p.EstaActivo == true)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return View(productosBajosStock);
        }



        // GET: Productos/Activar/5 
        public async Task<IActionResult> Activar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null || producto.EstaActivo)
            {
                TempData["ErrorMessage"] = "El producto no existe o ya se encuentra activo.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }

            return View(producto);
        }

        [HttpPost, ActionName("Activar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivarConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            if (producto.EstaActivo)
            {
                TempData["ErrorMessage"] = "El producto ya se encuentra activo.";
                return RedirectToAction(nameof(Index), new { showInactive = false }); 
            }

            producto.EstaActivo = true; 
            _context.Update(producto);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Producto activado correctamente.";
            return RedirectToAction(nameof(Index), new { showInactive = false });
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id && e.EstaActivo == true);
        }

        public sealed class ProductoCsvRecordMap : CsvHelper.Configuration.ClassMap<ProductoCsvRecord>
        {
            public ProductoCsvRecordMap()
            {
                Map(m => m.CodigoBarra).Index(0).Optional();
                Map(m => m.Nombre).Index(1);
                Map(m => m.Descripcion).Index(2);
                Map(m => m.Precio).Index(3);
                Map(m => m.Stock).Index(4);
            }
        }
   
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }

        [HttpGet] 
        public async Task<IActionResult> GetPrecio(int id) 
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new { message = "Producto no encontrado." });
            }

            return Json(new { precio = producto.Precio });
        }
    }
}

