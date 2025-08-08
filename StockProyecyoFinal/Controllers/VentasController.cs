using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StockProyecyoFinal.Models;


namespace StockProyecyoFinal.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly AppDBcontexto _context;

        public VentasController(AppDBcontexto context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index(string searchStringNombre, int? pageNumbrer, bool showInactive = false)
        {
            ViewData["CurrentFilterNombre"] = searchStringNombre;
            ViewData["ShowInactive"] = showInactive;

            IQueryable<Venta> ventas = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles) 
                    .ThenInclude(dv => dv.Producto)
                .OrderByDescending(v => v.Fecha);


            if (showInactive)
            {
                ventas = ventas.Where(v => v.EstaActiva == false);
                ViewData["ShowingInactive"] = true;
            }
            else
            {
                ventas = ventas.Where(v => v.EstaActiva == true);
                ViewData["ShowingInactive"] = false; 
            }
            if (!string.IsNullOrEmpty(searchStringNombre))
            {
                ventas = ventas.Where(v => v.Cliente != null && v.Cliente.Nombre.Contains(searchStringNombre));
            }

            int pageSize = 10;
            int currentPage = pageNumbrer ?? 1;

            var totalItems = await ventas.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if(currentPage > totalPages && totalPages > 0)
            {
                currentPage = totalPages;
            }
            else if (totalPages == 0 && currentPage != 1)
            {
                currentPage = 1;
            }

            var ventasPagina = await ventas 
                .OrderBy(v  => v.Cliente)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            foreach (var venta in ventasPagina)
            {
                foreach (var detalle in venta.Detalles)
                {
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                }
                venta.Total = venta.Detalles.Sum(d => d.Subtotal);
            }



            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages;
            ViewData["PageSize"] = pageSize;
            

            return View(ventasPagina);

        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                .ThenInclude(dv => dv.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null)
            {
                return NotFound();
            }

            foreach (var detalle in venta.Detalles)
            {
                detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
            }
            venta.Total = venta.Detalles.Sum(d => d.Subtotal);


            return View(venta);
        }

        // GET: Ventas/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.ClienteId = new SelectList(_context.Clientes.Where(c => c.EstaActivo == true).OrderBy(c => c.Nombre), "Id", "Nombre");

            ViewBag.ProductosDisponibles = await _context.Productos
                                                    .Where(p => p.EstaActivo == true)
                                                    .OrderBy(p => p.Nombre)
                                                    .Select(p => new
                                                    {
                                                        id = p.Id,
                                                        nombre = p.Nombre,
                                                        precio = p.Precio,
                                                        stock = p.Stock
                                                    })
                                                    .ToListAsync();
            ViewBag.ProductoDisponible =new SelectList( _context.Productos.Where(p => p.EstaActivo == true).OrderBy(p => p.Nombre), "Id", "Nombre");
            return View();
        }

        // POST: Ventas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VentaViewModel model)
        {
            ViewBag.ClienteId = new SelectList(_context.Clientes.Where(c => c.EstaActivo == true).OrderBy(c => c.Nombre), "Id", "Nombre", model.ClienteId);
            ViewBag.ProductosDisponibles = await _context.Productos
                                                    .Where(p => p.EstaActivo == true)
                                                    .OrderBy(p => p.Nombre)
                                                    .Select(p => new
                                                    {
                                                        id = p.Id,
                                                        nombre = p.Nombre,
                                                        precio = p.Precio,
                                                        stock = p.Stock
                                                    })
                                                    .ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Items == null || !model.Items.Any())
            {
                ModelState.AddModelError("", "Debe seleccionar al menos un producto para la venta.");
                return View(model);
            }

            var venta = new Venta
            {
                Fecha = DateTime.Now,
                ClienteId = model.ClienteId,
                Detalles = new List<DetalleVenta>(),
                EstaActiva = true
            };

            decimal totalVenta = 0;

            foreach (var itemViewModel in model.Items)
            {

                if (itemViewModel.ProductoId == 0 || itemViewModel.Cantidad <= 0)
                {
                    ModelState.AddModelError("", "Los productos deben tener un ID y una cantidad válida (mayor a cero).");
                    return View(model);
                }

                var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == itemViewModel.ProductoId && p.EstaActivo == true);

                if (producto == null)
                {
                    ModelState.AddModelError("", $"El producto con ID {itemViewModel.ProductoId} no fue encontrado o está inactivo.");
                    return View(model);
                }
                if (producto.Stock < itemViewModel.Cantidad)
                {
                    ModelState.AddModelError("", $"No hay suficiente stock para el producto '{producto.Nombre}'. Stock disponible: {producto.Stock}. Cantidad solicitada: {itemViewModel.Cantidad}.");
                    return View(model);
                }

                var detalleVenta = new DetalleVenta
                {
                    ProductoId = itemViewModel.ProductoId,
                    Cantidad = (int)itemViewModel.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = itemViewModel.Cantidad * producto.Precio
                };

                venta.Detalles.Add(detalleVenta);
                totalVenta += detalleVenta.Subtotal;

                producto.Stock -= (int)itemViewModel.Cantidad;
                _context.Update(producto);
            }

            venta.Total = totalVenta; 

            _context.Add(venta);
            await _context.SaveChangesAsync(); 

            return RedirectToAction(nameof(Index));
        }

        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
              .Include(v => v.Detalles)
              .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null)
            {
                return NotFound();
            }
            foreach (var detalle in venta.Detalles)
            {
                detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
            }
            venta.Total = venta.Detalles.Sum(d => d.Subtotal);

            ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.EstaActivo == true), "Id", "Nombre", venta.ClienteId);
            ViewData["Productos"] = new SelectList(_context.Productos.Where(p => p.EstaActivo == true), "Id", "Nombre");

            return View(venta); 
        }

        // POST: Ventas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VentaViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.EstaActivo == true), "Id", "Nombre", model.ClienteId);
            ViewData["Productos"] = new SelectList(_context.Productos.Where(p => p.EstaActivo == true), "Id", "Nombre");

            if (!ModelState.IsValid)
            {
                if (model.Detalles != null)
                {
                    foreach (var detalleVm in model.Detalles)
                    {
                        var producto = await _context.Productos.FindAsync(detalleVm.ProductoId);
                        if (producto != null)
                        {
                            detalleVm.PrecioUnitario = producto.Precio;
                            detalleVm.Subtotal = detalleVm.Cantidad * detalleVm.PrecioUnitario;
                        }
                    }
                    model.Total = model.Detalles.Sum(d => d.Subtotal);
                }
                return View(model);
            }

            var ventaToUpdate = await _context.Ventas
                .Include(v => v.Detalles)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (ventaToUpdate == null)
            {
                return NotFound();
            }
            ventaToUpdate.Fecha = model.Fecha;
            ventaToUpdate.ClienteId = model.ClienteId;


            var existingDetalleIds = ventaToUpdate.Detalles.Select(d => d.Id).ToList();

            var formDetalleIds = model.Detalles.Where(d => d.Id != 0).Select(d => d.Id).ToHashSet();

            var detallesToRemove = ventaToUpdate.Detalles
                .Where(d => !formDetalleIds.Contains(d.Id))
                .ToList();

            foreach (var detalle in detallesToRemove)
            {
                var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                if (producto != null)
                {
                    producto.Stock += detalle.Cantidad;
                    _context.Update(producto);
                }
                _context.DetallesVenta.Remove(detalle);
            }

            decimal newCalculatedTotal = 0;

            foreach (var detalleFromForm in model.Detalles)
            {
                var productoDb = await _context.Productos.FindAsync(detalleFromForm.ProductoId);

                if (productoDb == null)
                {
                    ModelState.AddModelError("", $"Producto con ID {detalleFromForm.ProductoId} no encontrado en la base de datos o inactivo.");
                    return View(model); 
                }

                if (detalleFromForm.Cantidad <= 0)
                {
                    ModelState.AddModelError("", $"La cantidad para el producto '{productoDb.Nombre}' debe ser mayor que cero.");
                    return View(model);
                }

                DetalleVenta currentDetalle;

                if (detalleFromForm.Id == 0) 
                {
                    currentDetalle = new DetalleVenta();
                    currentDetalle.VentaId = ventaToUpdate.Id;
                    _context.DetallesVenta.Add(currentDetalle); 
                                                                
                    if (productoDb.Stock < detalleFromForm.Cantidad)
                    {
                        ModelState.AddModelError("", $"No hay suficiente stock para el producto '{productoDb.Nombre}'. Stock disponible: {productoDb.Stock}. Cantidad solicitada: {detalleFromForm.Cantidad}.");
                        return View(model);
                    }
                    productoDb.Stock -= (int)detalleFromForm.Cantidad;
                }
                else 
                {
                    currentDetalle = ventaToUpdate.Detalles.FirstOrDefault(d => d.Id == detalleFromForm.Id);
                    if (currentDetalle == null)
                    {
                        continue;
                    }

                    var oldCantidad = currentDetalle.Cantidad;
                    var cantidadDiff = detalleFromForm.Cantidad - oldCantidad;

                    if (cantidadDiff != 0)
                    {
                        if (cantidadDiff > 0) 
                        {
                            if (productoDb.Stock < cantidadDiff)
                            {
                                ModelState.AddModelError("", $"No hay suficiente stock para el producto '{productoDb.Nombre}'. Stock disponible: {productoDb.Stock}. Necesario adicional: {cantidadDiff}.");
                                return View(model);
                            }
                            productoDb.Stock -= (int)cantidadDiff;
                        }
                        else 
                        {
                            productoDb.Stock -= (int)cantidadDiff;
                        }
                    }
                }

                currentDetalle.ProductoId = detalleFromForm.ProductoId;
                currentDetalle.Cantidad = (int)detalleFromForm.Cantidad; 
                currentDetalle.PrecioUnitario = productoDb.Precio;
                currentDetalle.Subtotal = currentDetalle.Cantidad * currentDetalle.PrecioUnitario;

                newCalculatedTotal += currentDetalle.Subtotal;

                _context.Update(productoDb); 
            }

            ventaToUpdate.Total = newCalculatedTotal;

            try
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VentaExists(ventaToUpdate.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al intentar guardar la venta: " + ex.Message);
                ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.EstaActivo == true), "Id", "Nombre", model.ClienteId);
                ViewData["Productos"] = new SelectList(_context.Productos.Where(p => p.EstaActivo == true), "Id", "Nombre");
                return View(model);
            }
        }


        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                 .Include(v => v.Detalles)
                   .ThenInclude(dv => dv.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null || !venta.EstaActiva)
            {
                return NotFound();
            }

            return View(venta);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
            {
                return NotFound();
            }
            if (!venta.EstaActiva)
            {
                TempData["ErrorMessage"] = "La venta ya se encuentra inactiva.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }
            venta.EstaActiva = false;
            foreach (var detalle in venta.Detalles)
            {
                var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                if (producto != null)
                {
                    producto.Stock += detalle.Cantidad; 
                    _context.Update(producto);
                }
            }

            _context.Update(venta);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Venta eliminada lógicamente (desactivada) correctamente. Stock de productos restaurado.";
            return RedirectToAction(nameof(Index), new { showInactive = false });
        }


        // GET: Ventas/Activar/5 (para confirmar la activación)
        public async Task<IActionResult> Activar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(dv => dv.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null || venta.EstaActiva)
            {
                TempData["ErrorMessage"] = "La venta no existe o ya se encuentra activa.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }
            return View(venta);
        }

        // POST: Ventas/Activar/5 (Confirmación de activación)
        [HttpPost, ActionName("Activar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivarConfirmed(int id)
        {
            var venta = await _context.Ventas
                                .Include(v => v.Detalles)
                                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
            {
                return NotFound();
            }

            if (venta.EstaActiva)
            {
                TempData["ErrorMessage"] = "La venta ya se encuentra activa.";
                return RedirectToAction(nameof(Index), new { showInactive = false }); 
            }


            foreach (var detalle in venta.Detalles)
            {
                var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                if (producto == null || !producto.EstaActivo || producto.Stock < detalle.Cantidad)
                {
                    string productName = producto?.Nombre ?? $"ID {detalle.ProductoId}";
                    TempData["ErrorMessage"] = $"No se pudo activar la venta: Stock insuficiente o producto inactivo para '{productName}'. Stock disponible: {producto?.Stock ?? 0}, necesario: {detalle.Cantidad}.";
                    return RedirectToAction(nameof(Activar), new { id = venta.Id });
                }
            }

            foreach (var detalle in venta.Detalles)
            {
                var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                producto.Stock -= detalle.Cantidad; 
                _context.Update(producto);
            }

            venta.EstaActiva = true; 
            _context.Update(venta);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Venta activada correctamente. Stock de productos ajustado.";
            return RedirectToAction(nameof(Index), new { showInactive = false });
        }

        private bool VentaExists(int id)
        {
            return _context.Ventas.Any(e => e.Id == id && e.EstaActiva == true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
