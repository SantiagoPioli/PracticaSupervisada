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
    public class ClientesController : Controller
    {
        private readonly AppDBcontexto _context;

        public ClientesController(AppDBcontexto context)
        {
            _context = context;
        }
      
        // GET: Clientes
        public async Task<IActionResult> Index(string? searchStringNombre, int? pageNumber, bool showInactive = false)
        {
            ViewData["CurrentFilterNombre"] = searchStringNombre;
            ViewData["ShowInactive"] = showInactive;


            IQueryable<Cliente> clientes = _context.Clientes;

            if (showInactive)
            {
                clientes = clientes.Where(c => c.EstaActivo == false);
            }
            else
            {
                clientes = clientes.Where(c => c.EstaActivo == true);
            }

            if (!string.IsNullOrEmpty(searchStringNombre))
            {
                clientes = clientes.Where(c => c.Nombre.Contains(searchStringNombre));
            }



            int pageSize = 10;
            int currentPage = pageNumber ?? 1;

            var totalItems = await clientes.CountAsync();

            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (currentPage > totalPages && totalPages > 0)
            {
                currentPage = totalPages;
            }
            else if (totalPages == 0 && currentPage != 1)
            {
                currentPage = 1;
            }

            var clientePagina = await clientes 
                .OrderBy(c => c.Nombre)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            clientes = clientes.OrderBy(c => c.Nombre);

            ViewData["CurrentPage"] = currentPage;
            ViewData["TotalPages"] = totalPages ;
            ViewData["PageSize"] = pageSize;


            return View(clientePagina);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Telefono,Direccion")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.EstaActivo = true;
                _context.Add(cliente);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null )
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Telefono,Direccion, EstaActivo")] Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                        _context.Update(cliente);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cliente actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.Id))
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
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null || !cliente.EstaActivo)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            if (!cliente.EstaActivo)
            {
                TempData["ErrorMessage"] = "El cliente ya se encuentra inactivo.";
                return RedirectToAction(nameof(Index), new { showInactive = true });
            }

            cliente.EstaActivo = false;
            _context.Update(cliente);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cliente eliminado lógicamente (desactivado) correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Clientes/Activar/5
        public async Task<IActionResult> Activar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null || cliente.EstaActivo)
            {
                TempData["ErrorMessage"] = "El cliente no existe o ya se encuentra activo.";
                return RedirectToAction(nameof(Index), new { showInactive = true }); 
            }

            return View(cliente);
        }

        // POST: Clientes/Activar/5
        [HttpPost, ActionName("Activar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivarConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            if (cliente.EstaActivo)
            {
                TempData["ErrorMessage"] = "El cliente ya se encuentra activo.";
                return RedirectToAction(nameof(Index), new { showInactive = false });
            }

            cliente.EstaActivo = true; 
            _context.Update(cliente);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cliente activado correctamente.";
            return RedirectToAction(nameof(Index), new { showInactive = false }); 
        }
        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}
