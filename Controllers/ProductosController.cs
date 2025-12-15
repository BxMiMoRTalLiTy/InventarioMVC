using InventarioMVC.Data;
using InventarioMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;   
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace InventarioMVC.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ProductosController> _logger;

        public ProductosController(AppDbContext context, IWebHostEnvironment webHostEnvironment, ILogger<ProductosController> logger)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Productos
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Productos.Include(p => p.Categoria);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Productos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        // GET: Productos/Create
        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre");
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Precio,Stock,CategoriaId")] Producto producto, IFormFile imagen)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                return View(producto);
            }

            if (imagen != null && imagen.Length > 0)
            {
                try
                {
                    producto.RutaImagen = await SaveImageAsync(imagen);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving uploaded image");
                    ModelState.AddModelError(string.Empty, "There was an error saving the image. Try again or remove the image.");
                    ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                    return View(producto);
                }
            }

            try
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error saving product to database");
                ModelState.AddModelError(string.Empty, "There was a problem saving the product. Check logs for details.");
                ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                return View(producto);
            }
        }

        // GET: Productos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Precio,Stock,CategoriaId,RutaImagen")] Producto producto, IFormFile imagen)
        {
            if (id != producto.Id) return NotFound();

            var original = await _context.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (original == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                return View(producto);
            }

            if (imagen != null && imagen.Length > 0)
            {
                try
                {
                    producto.RutaImagen = await SaveImageAsync(imagen);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving uploaded image during edit");
                    ModelState.AddModelError(string.Empty, "There was an error saving the image. Try again or remove the image.");
                    ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                    return View(producto);
                }
            }
            else
            {
                producto.RutaImagen = original.RutaImagen;
            }

            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!ProductoExists(producto.Id))
                {
                    return NotFound();
                }
                _logger.LogError(ex, "Concurrency error updating product");
                ModelState.AddModelError(string.Empty, "There was a concurrency error updating the product.");
                ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                return View(producto);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error updating product in database");
                ModelState.AddModelError(string.Empty, "There was an error updating the product.");
                ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", producto.CategoriaId);
                return View(producto);
            }
        }

        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }

        private async Task<string?> SaveImageAsync(IFormFile imagen)
        {
            if (imagen == null || imagen.Length == 0) return null;

            // Ensure web root path is set; fallback to project/wwwroot
            string webRootPath = _webHostEnvironment?.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            string carpeta = Path.Combine(webRootPath, "imagenes");
            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            // Sanitize file name and create unique name
            var originalFileName = Path.GetFileName(imagen.FileName) ?? "upload";
            var extension = Path.GetExtension(originalFileName);
            var nombreArchivo = Guid.NewGuid().ToString("N") + extension;
            var rutaArchivo = Path.Combine(carpeta, nombreArchivo);

            // Save file
            using (var stream = new FileStream(rutaArchivo, FileMode.Create))
            {
                await imagen.CopyToAsync(stream);
            }

            // Return relative web path
            return "/imagenes/" + nombreArchivo;
        }
    }
}