using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class UrunController : Controller
{
    private readonly AppDbContext _db;

    public UrunController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var urunler = _db.Urunler.ToList();
        return View(urunler);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Urun urun)
    {
        _db.Urunler.Add(urun);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var urun = _db.Urunler.Find(id);
        if (urun == null) return NotFound();
        return View(urun);
    }

    [HttpPost]
    public IActionResult Edit(Urun urun)
    {
        _db.Urunler.Update(urun);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var urun = _db.Urunler.Find(id);
        if (urun != null)
        {
            _db.Urunler.Remove(urun);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var urun = _db.Urunler.Include(u => u.Id).FirstOrDefault(u => u.Id == id);
        if (urun == null) return NotFound();
        return View(urun);
    }
}
