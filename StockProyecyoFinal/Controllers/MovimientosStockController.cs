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
    public class MovimientosStockController : Controller
    {
        private readonly AppDBcontexto _context;

        public MovimientosStockController(AppDBcontexto context)
        {
            _context = context;
        }

        // GET: MovimientosStock (Listar todos los movimientos)
        public async Task<IActionResult> Index()
        {
            var movimientos = await _context.MovimientosStock.Include(m => m.Producto).OrderByDescending(m => m.FechaMovimiento).ToListAsync();
            return View(movimientos);
        }

        // GET: MovimientosStock/RegistrarEntrada (Mostrar formulario para entrada)
        public async Task<IActionResult> RegistrarEntrada()
        {
            ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre");
            return View();
        }

        // POST: MovimientosStock/RegistrarEntrada (Guardar entrada de stock)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarEntrada([Bind("ProductoId,Cantidad,Descripcion")] MovimientoStock movimiento)
        {
            if (ModelState.IsValid)
            {
                movimiento.Tipo = TipoMovimiento.Entrada;
                movimiento.FechaMovimiento = DateTime.Now;

                _context.Add(movimiento);

                var producto = await _context.Productos.FindAsync(movimiento.ProductoId);
                if (producto == null)
                {
                    ModelState.AddModelError("", "Producto no encontrado.");
                    ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre", movimiento.ProductoId);
                    return View(movimiento);
                }

                producto.Stock += movimiento.Cantidad;
                _context.Update(producto);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
            }

            ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }


        // GET: MovimientosStock/RegistrarSalida (Mostrar formulario para salida)
        public async Task<IActionResult> RegistrarSalida()
        {
            ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre");
            return View();
        }

        // POST: MovimientosStock/RegistrarSalida (Guardar salida de stock)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarSalida([Bind("ProductoId,Cantidad,Descripcion")] MovimientoStock movimiento)
        {
            if (ModelState.IsValid)
            {
                movimiento.Tipo = TipoMovimiento.Salida;
                movimiento.FechaMovimiento = DateTime.Now; 

                var producto = await _context.Productos.FindAsync(movimiento.ProductoId);
                if (producto == null)
                {
                    ModelState.AddModelError("", "Producto no encontrado.");
                    ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre", movimiento.ProductoId);
                    return View(movimiento);
                }

                if (producto.Stock < movimiento.Cantidad)
                {
                    ModelState.AddModelError("Cantidad", "No hay suficiente stock para esta salida. Stock actual: " + producto.Stock);
                    ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre", movimiento.ProductoId);
                    return View(movimiento);
                }

                _context.Add(movimiento);

                producto.Stock -= movimiento.Cantidad;
                _context.Update(producto);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
            }

            ViewData["ProductoId"] = new SelectList(await _context.Productos.OrderBy(p => p.Nombre).ToListAsync(), "Id", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }
    }
}
