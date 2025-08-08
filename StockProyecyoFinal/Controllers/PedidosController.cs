using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StockProyecyoFinal.Models;
using QuestPDF.Fluent; 
using QuestPDF.Helpers; 
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace StockProyecyoFinal.Controllers
{
    [Authorize]
    public class PedidosController : Controller
    {
        private readonly AppDBcontexto _context;

        public PedidosController(AppDBcontexto context)
        {
            _context = context;
        }

        // GET: Pedidos
        public async Task<IActionResult> Index(string? searchCliente, int? pageNumber, string sortOrder, string estado)
        {
            ViewData["CurrentSort"] = sortOrder; 
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["ClientSortParm"] = sortOrder == "Client" ? "client_desc" : "Client";
            ViewData["TotalSortParm"] = sortOrder == "Total" ? "total_desc" : "Total";

            ViewData["CurrentFilterCliente"] = searchCliente;
            ViewData["CurrentEstado"] = estado;

            var pedidos = _context.Pedidos
                   .Include(p => p.Cliente)
                   .Include(p => p.Detalles) 
                   .AsQueryable();


            if (!string.IsNullOrEmpty(searchCliente))
            {
                pedidos = pedidos.Where(p => p.Cliente != null && p.Cliente.Nombre.Contains(searchCliente));
            }

            if (!String.IsNullOrEmpty(estado))
            {

                if (Enum.TryParse(estado, out EstadoPedido estadoEnum))
                {
                    pedidos = pedidos.Where(p => p.Estado == estadoEnum);
                }
            }

            switch (sortOrder)
            {
                case "Date":
                    pedidos = pedidos.OrderBy(p => p.FechaPedido);
                    break;
                case "date_desc":
                    pedidos = pedidos.OrderByDescending(p => p.FechaPedido);
                    break;
                case "Client":
                    pedidos = pedidos.OrderBy(p => p.Cliente.Nombre);
                    break;
                case "client_desc":
                    pedidos = pedidos.OrderByDescending(p => p.Cliente.Nombre);
                    break;
                case "Total":
                    pedidos = pedidos.OrderBy(p => p.TotalPedido);
                    break;
                case "total_desc":
                    pedidos = pedidos.OrderByDescending(p => p.TotalPedido);
                    break;
                default:
                    pedidos = pedidos.OrderByDescending(p => p.FechaPedido); 
                    break;
            }
            return View(await pedidos.ToListAsync());


        }

        public async Task<IActionResult> ChangeStatus(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }
            return View(pedido);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, [Bind("Id,Estado")] Pedido pedido)
        {
            if (id != pedido.Id)
            {
                return NotFound();
            }

            var pedidoToUpdate = await _context.Pedidos.FindAsync(id);
            if (pedidoToUpdate == null)
            {
                return NotFound();
            }
            pedidoToUpdate.Estado = pedido.Estado;
            try
            {
                _context.Update(pedidoToUpdate);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PedidoExists(pedido.Id))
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

          // GET: Pedidos/DownloadPdf/5
        public async Task<IActionResult> DownloadPdf(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                                       .Include(p => p.Cliente)
                                       .Include(p => p.Detalles)
                                       .FirstOrDefaultAsync(m => m.Id == id); 

            if (pedido == null)
            {
                return NotFound();
            }

            byte[] pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36); 
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10)); 

                    page.Header()
                        .Text($"Orden de Pedido #{pedido.Id}")
                        .SemiBold().FontSize(16).AlignCenter();

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(10); 

                            column.Item().Text(text =>
                            {
                                text.Span("Cliente: ").SemiBold();
                                text.Span(pedido.Cliente?.Nombre ?? "N/A");
                            });
                            column.Item().Text(text =>
                            {
                                text.Span("Fecha del Pedido: ").SemiBold();
                                text.Span(pedido.FechaPedido.ToString("dd/MM/yyyy HH:mm"));
                            });
                            column.Item().Text(text =>
                            {
                                text.Span("Estado: ").SemiBold();
                                text.Span(pedido.Estado.ToString());
                            });

                            if (pedido.Detalles != null && pedido.Detalles.Any())
                            {
                                column.Item().Element(container =>
                                container.Text("Detalles de los Artículos")
                                         .SemiBold()
                                         .FontSize(12)

                            ); 

                                column.Item().Element(container =>
                                    container.Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn(3);    
                                            columns.RelativeColumn(1);    
                                            columns.RelativeColumn(1.5f); 
                                            columns.RelativeColumn(1.5f);
                                        });

                                        table.Header(header =>
                                        {
                                            header.Cell().Element(CellStyle).Text("Artículo");
                                            header.Cell().Element(CellStyle).Text("Cantidad (Kg)");
                                            header.Cell().Element(CellStyle).Text("Precio Unitario");
                                            header.Cell().Element(CellStyle).Text("Subtotal");
                                        });

                                        foreach (var detalle in pedido.Detalles)
                                        {
                                            table.Cell().Element(CellStyle).Text(detalle.NombreFrutaVerdura ?? "N/A");
                                            table.Cell().Element(CellStyle).AlignRight().Text(detalle.CantidadKg.ToString("F2"));
                                            table.Cell().Element(CellStyle).AlignRight().Text(detalle.PrecioUnitarioKg.ToString("C"));
                                            table.Cell().Element(CellStyle).AlignRight().Text(detalle.Subtotal.ToString("C"));
                                        }

                                        table.Cell().ColumnSpan(3).Element(CellStyle).BorderTop(1).AlignRight().Text("TOTAL GENERAL:").SemiBold();
                                        table.Cell().Element(CellStyle).BorderTop(1).AlignRight().Text(pedido.TotalPedido.ToString("C")).SemiBold();
                                    })
                                );

                                IContainer CellStyle(IContainer container) =>
                                    container.Padding(5).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            }

                        });

                      page.Footer()
                     .AlignRight()
                     .Text(x =>
                     {
                         x.Span("Página ").FontSize(8);
                         x.CurrentPageNumber().FontSize(8);
                         x.Span(" de ").FontSize(8);
                         x.TotalPages().FontSize(8);
                     });
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Pedido_{pedido.Id}.pdf");
        }

        // GET: Pedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)   
                .ThenInclude(dp => dp.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // GET: Pedidos/Create
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre");

            var nuevoPedido = new Pedido
            {
                Detalles = new List<DetallePedido>()
            };
            return View(nuevoPedido);
        }

        // POST: Pedidos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create([Bind("ClienteId,FechaPedido,Estado,Detalles")] Pedido pedido)
        {
            if (pedido.Detalles == null)
            {
                pedido.Detalles = new List<DetallePedido>();
            }
            if (!pedido.Detalles.Any())
            {
                ModelState.AddModelError("", "Debe añadir al menos un articulo al pedido.");
            }
            else
            {
                pedido.TotalPedido = 0;

                foreach (var detalle in pedido.Detalles)
                {
                    detalle.ProductoId = null;

                    if (string.IsNullOrWhiteSpace(detalle.NombreFrutaVerdura))
                    {
                        ModelState.AddModelError("", "El nombre de Fruta/Verdura es obligatorio");
                    }
                    if (detalle.CantidadKg <= 0 || detalle.PrecioUnitarioKg <= 0)
                    {
                        ModelState.AddModelError("", "La cantidad y el precio unitario deben ser mayores a 0.");
                    }
                    if (ModelState.IsValid)
                    {
                        detalle.Subtotal = detalle.CantidadKg * detalle.PrecioUnitarioKg;
                        pedido.TotalPedido += detalle.Subtotal;
                    }
                }
            }
            if (ModelState.IsValid)
            {
                pedido.FechaPedido = DateTime.Now;
                pedido.Estado = EstadoPedido.Pendiente;
                
                _context.Add(pedido);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", pedido.ClienteId);
            
            return View(pedido);
        }

        // GET: Pedidos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Detalles) 
                               .FirstOrDefaultAsync(p => p.Id == id);
            if (pedido == null)
            {
                return NotFound();
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Direccion", pedido.ClienteId);
            return View(pedido);
        }

        // POST: Pedidos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaPedido,ClienteId,Estado,Detalles")] Pedido pedido)
        {
            if (id != pedido.Id)
            {
                return NotFound();
            }

            var pedidoToUpdate = await _context.Pedidos
                                               .Include(p => p.Detalles)
                                               .FirstOrDefaultAsync(p => p.Id == id);

            if (pedidoToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Pedido>(
                pedidoToUpdate,
                "",
                p => p.FechaPedido, p => p.ClienteId, p => p.Estado))
            {
                var submittedDetailIds = pedido.Detalles?.Where(d => d.Id != 0).Select(d => d.Id).ToList() ?? new List<int>();

                foreach (var existingDetalle in pedidoToUpdate.Detalles.ToList())
                {
                    if (!submittedDetailIds.Contains(existingDetalle.Id))
                    {
                        _context.DetallePedidos.Remove(existingDetalle);
                    }
                }

                pedidoToUpdate.TotalPedido = 0;

                var submittedDetailsList = pedido.Detalles?.ToList();

                for (int i = 0; i < (pedido.Detalles?.Count ?? 0); i++)
                {
                    var submittedDetalle = submittedDetailsList[i];

                    if (string.IsNullOrWhiteSpace(submittedDetalle.NombreFrutaVerdura))
                    {
                        ModelState.AddModelError($"Detalles[{i}].NombreFrutaVerdura", "El nombre de la fruta/verdura es obligatorio.");
                    }
                    if (submittedDetalle.CantidadKg <= 0)
                    {
                        ModelState.AddModelError($"Detalles[{i}].CantidadKg", "La cantidad (Kg) debe ser mayor a 0.");
                    }
                    if (submittedDetalle.PrecioUnitarioKg <= 0)
                    {
                        ModelState.AddModelError($"Detalles[{i}].PrecioUnitarioKg", "El precio unitario (Kg) debe ser mayor a 0.");
                    }

                    if (submittedDetalle.Id > 0)
                    {
                        var existingDetalle = pedidoToUpdate.Detalles.FirstOrDefault(d => d.Id == submittedDetalle.Id);
                        if (existingDetalle != null)
                        {
                            existingDetalle.NombreFrutaVerdura = submittedDetalle.NombreFrutaVerdura;
                            existingDetalle.CantidadKg = submittedDetalle.CantidadKg;
                            existingDetalle.PrecioUnitarioKg = submittedDetalle.PrecioUnitarioKg;
                            existingDetalle.Subtotal = submittedDetalle.CantidadKg * submittedDetalle.PrecioUnitarioKg;
                        }
                        else
                        {
                            ModelState.AddModelError($"Detalles[{i}].Id", "El detalle del pedido no pudo ser encontrado para actualización.");
                        }
                    }
                    else
                    {
                        submittedDetalle.ProductoId = null; 
                        submittedDetalle.Subtotal = submittedDetalle.CantidadKg * submittedDetalle.PrecioUnitarioKg;
                        pedidoToUpdate.Detalles.Add(submittedDetalle);
                    }
                    pedidoToUpdate.TotalPedido += submittedDetalle.Subtotal;
                }

            }

            if (!pedidoToUpdate.Detalles.Any())
            {
                ModelState.AddModelError("Detalles", "El pedido debe contener al menos un artículo.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pedidoToUpdate);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Pedido actualizado correctamente!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PedidoExists(pedidoToUpdate.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", pedidoToUpdate.ClienteId); 
            return View(pedidoToUpdate);
        }


        // GET: Pedidos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)
                .ThenInclude(dp => dp.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pedido = await _context.Pedidos
                 .Include(p => p.Detalles) 
                .FirstOrDefaultAsync(p => p.Id == id);
            if (pedido != null)
            {
                _context.DetallePedidos.RemoveRange(pedido.Detalles);
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync(); _context.Pedidos.Remove(pedido);
            }
            return RedirectToAction(nameof(Index));
            
        }

        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.Id == id);
        }
    }
}
