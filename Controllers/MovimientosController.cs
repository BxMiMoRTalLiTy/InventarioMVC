using InventarioMVC.Data;
using InventarioMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioMVC.Controllers
{
    [Authorize]
    public class MovimientosController : Controller
    {
        private readonly AppDbContext _context;

        public MovimientosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Movimientos
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Movimientos.Include(m => m.Producto);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Movimientos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimiento = await _context.Movimientos
                .Include(m => m.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimiento == null)
            {
                return NotFound();
            }

            return View(movimiento);
        }

        // GET: Movimientos/Create
        public IActionResult Create()
        {
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre");
            return View();
        }

        // POST: Movimientos/Create  (ANEXO C COMPLETO)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movimiento movimiento)
        {
            if (ModelState.IsValid)
            {
                // 1. Obtener el producto relacionado
                var producto = await _context.Productos.FindAsync(movimiento.ProductoId);
                if (producto == null)
                {
                    ModelState.AddModelError("", "Producto no encontrado.");
                    ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", movimiento.ProductoId);
                    return View(movimiento);
                }

                // 2. Actualizar stock
                if (movimiento.EsEntrada)
                {
                    // es entrada -> sumar
                    producto.Stock += movimiento.Cantidad;
                }
                else
                {
                    // es salida -> restar
                    if (producto.Stock < movimiento.Cantidad)
                    {
                        ModelState.AddModelError("", "No hay suficiente stock para esta salida.");
                        ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", movimiento.ProductoId);
                        return View(movimiento);
                    }

                    producto.Stock -= movimiento.Cantidad;
                }

                // 3. Asignar fecha automáticamente
                movimiento.Fecha = DateTime.Now;

                // 4. Guardar movimiento + actualización del producto
                _context.Movimientos.Add(movimiento);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }

        // GET: Movimientos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimiento = await _context.Movimientos.FindAsync(id);
            if (movimiento == null)
            {
                return NotFound();
            }

            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }

        // POST: Movimientos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movimiento movimiento)
        {
            if (id != movimiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // NOTA: Editar movimientos NO altera el stock (solo creación lo hace)
                    _context.Update(movimiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoExists(movimiento.Id))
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

            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }

        // GET: Movimientos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimiento = await _context.Movimientos
                .Include(m => m.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimiento == null)
            {
                return NotFound();
            }

            return View(movimiento);
        }

        // POST: Movimientos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimiento = await _context.Movimientos.FindAsync(id);
            if (movimiento != null)
            {
                _context.Movimientos.Remove(movimiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovimientoExists(int id)
        {
            return _context.Movimientos.Any(e => e.Id == id);
        }
    }
}