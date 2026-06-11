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
        var urunler = _db.Urunler.OrderBy(u => u.Kod).ToList();
        return View(urunler);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Urun urun)
    {
        if (ModelState.IsValid)
        {
            if (_db.Urunler.Any(u => u.Kod == urun.Kod))
            {
                ModelState.AddModelError("Kod", "Bu ürün kodu zaten kayıtlı!");
                return View(urun);
            }
            _db.Urunler.Add(urun);
            _db.SaveChanges();
            TempData["Success"] = "Ürün başarıyla eklendi.";
            return RedirectToAction("Index");
        }
        return View(urun);
    }

    public IActionResult Edit(int id)
    {
        var urun = _db.Urunler.Find(id);
        if (urun == null) return NotFound();
        return View(urun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Urun urun)
    {
        if (ModelState.IsValid)
        {
            if (_db.Urunler.Any(u => u.Kod == urun.Kod && u.Id != urun.Id))
            {
                ModelState.AddModelError("Kod", "Bu ürün kodu başka bir ürün tarafından kullanılıyor!");
                return View(urun);
            }
            _db.Urunler.Update(urun);
            _db.SaveChanges();
            TempData["Success"] = "Ürün başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
        return View(urun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var urun = _db.Urunler.Include(u => u.StokHareketleri).FirstOrDefault(u => u.Id == id);
        if (urun != null)
        {
            if (urun.StokHareketleri != null && urun.StokHareketleri.Any())
            {
                _db.StokHareketleri.RemoveRange(urun.StokHareketleri);
            }
            _db.Urunler.Remove(urun);
            _db.SaveChanges();
            TempData["Success"] = "Ürün ve stok hareketleri silindi.";
        }
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var urun = _db.Urunler.Include(u => u.StokHareketleri).FirstOrDefault(u => u.Id == id);
        if (urun == null) return NotFound();
        return View(urun);
    }
}
