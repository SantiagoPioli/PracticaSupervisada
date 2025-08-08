using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Helpers;
using StockProyecyoFinal.Models;

namespace StockProyecyoFinal.Controllers
{
    [Authorize]
    public class CategoriasController : Controller
    {
        private readonly AppDBcontexto _context;

        public CategoriasController(AppDBcontexto context)
        {
            _context = context;
        }

        // GET: Categorias
        public async Task<IActionResult> Index(string searchStringNombre, int? pageNumber, bool showInactive = false)
        {
            ViewData["CurrentFilterNombre"] = searchStringNombre;
            ViewData["ShowInactive"] = showInactive;
            IQueryable<Categoria> categorias = _context.Categorias;

            if (showInactive)
            {

                categorias = categorias.Where(c => c.EstaActiva == false);

            }
            else
            {

                categorias = categorias.Where(c => c.EstaActiva == true);

            }

            if (!string.IsNullOrEmpty(searchStringNombre))
            {
                categorias = categorias.Where(c => c.Nombre.Contains(searchStringNombre));
            }

            int pageSize = 10;
            int currentPage = pageNumber ?? 1;

            var totalItems = await categorias.CountAsync();

            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (currentPage > totalPages && totalPages > 0)
            {
                currentPage = totalPages;
            }
            else if (totalPages == 0 && currentPage != 1)
            {
                currentPage = 1;
            }

            var categoriasPagina = await categorias
               .OrderBy(c => c.Nombre)
               .Skip((currentPage - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();


            ViewData["CurrentPage"] = pageNumber ?? 1;
            ViewData["TotalPages"] = totalPages;
            ViewData["PageSize"] = pageSize;
           

           
            return View(await _context.Categorias.ToListAsync());
        }

        // GET: Categorias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(m => m.Id == id);
            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // GET: Categorias/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categorias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion")] Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                categoria.EstaActiva = true;
                _context.Add(categoria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        // GET: Categorias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: Categorias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,EstaActiva")] Categoria categoria)
        {
            if (id != categoria.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoria);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Categoría actualizada exitosamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaExists(categoria.Id))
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
            return View(categoria);
        }

        // GET: Categorias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null )
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(m => m.Id == id);
            if (categoria == null || !categoria.EstaActiva)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            if (!categoria.EstaActiva)
            {
                TempData["ErrorMessage"] = "La categoría ya se encuentra inactiva.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }

            var productosActivos = await _context.Productos.AnyAsync(p => p.CategoriaId == id && p.EstaActivo == true);
            if (productosActivos)
            {
                TempData["ErrorMessage"] = "No se puede desactivar la categoría porque tiene productos activos asociados. Desactive los productos primero.";
                return RedirectToAction(nameof(Delete), new { id = id });
            }

            categoria.EstaActiva = false;
            _context.Update(categoria);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Categoría eliminada lógicamente (desactivada) correctamente.";
            return RedirectToAction(nameof(Index), new { showInactive = false });
        }
        // GET: Categorias/Activar/5 
        public async Task<IActionResult> Activar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(m => m.Id == id);

            if (categoria == null || categoria.EstaActiva)
            {
                TempData["ErrorMessage"] = "La categoría no existe o ya se encuentra activa.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }

            return View(categoria);
        }

        // POST: Categorias/Activar/5 
        [HttpPost, ActionName("Activar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivarConfirmed(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            if (categoria.EstaActiva)
            {
                TempData["ErrorMessage"] = "La categoría ya se encuentra activa.";
                return RedirectToAction(nameof(Index), new { showInactive = false }); 
            }

            categoria.EstaActiva = true; 
            _context.Update(categoria);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Categoría activada correctamente.";
            return RedirectToAction(nameof(Index), new { showInactive = false });
        }
        private bool CategoriaExists(int id)
        {
            return _context.Categorias.Any(e => e.Id == id);
        }
    }
}
