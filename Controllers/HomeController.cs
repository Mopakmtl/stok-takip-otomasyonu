using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StokTakip.Models;
using StokTakip.Data;
using Microsoft.EntityFrameworkCore;

namespace StokTakip.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _db;

    public HomeController(ILogger<HomeController> logger, AppDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public IActionResult Index()
    {
        ViewBag.TotalProducts = _db.Urunler.Count();
        ViewBag.TotalStock = _db.Urunler.Sum(u => (int?)u.StokMiktari) ?? 0;
        var lowStock = _db.Urunler.Where(u => u.StokMiktari <= 10).ToList();
        ViewBag.LowStockCount = lowStock.Count;
        ViewBag.LowStockProducts = lowStock;
        ViewBag.RecentMovements = _db.StokHareketleri.Include(s => s.Urun).OrderByDescending(s => s.Tarih).Take(10).ToList();
        return View();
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
