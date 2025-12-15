using InventarioMVC.Data;
using InventarioMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace InventarioMVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Datos para el dashboard
            ViewBag.TotalProductos = _context.Productos.Count();
            ViewBag.StockTotal = _context.Productos.Sum(p => p.Stock);

            // Lista de productos con poco stock
            var alertas = _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Stock <= 5)
                .ToList();

            return View(alertas);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}