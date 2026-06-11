using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class StokHareketiController : Controller
{
    private readonly AppDbContext _db;

    public StokHareketiController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var hareketler = _db.StokHareketleri.Include(s => s.Urun).OrderByDescending(s => s.Tarih).ToList();
        return View(hareketler);
    }

    public IActionResult StokGiris()
    {
        ViewBag.Urunler = _db.Urunler.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult StokGiris(int urunId, int miktar, string aciklama)
    {
        var urun = _db.Urunler.Find(urunId);
        if (urun == null) return NotFound();

        urun.StokMiktari += miktar;

        var hareket = new StokHareketi
        {
            UrunId = urunId,
            Tip = "Giriş",
            Miktar = miktar,
            Tarih = DateTime.Now,
            Aciklama = aciklama
        };
        _db.StokHareketleri.Add(hareket);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult StokCikis()
    {
        ViewBag.Urunler = _db.Urunler.Where(u => u.StokMiktari > 0).ToList();
        return View();
    }

    [HttpPost]
    public IActionResult StokCikis(int urunId, int miktar, string aciklama)
    {
        var urun = _db.Urunler.Find(urunId);
        if (urun == null) return NotFound();

        if (urun.StokMiktari < miktar)
        {
            ViewBag.Urunler = _db.Urunler.Where(u => u.StokMiktari > 0).ToList();
            ViewBag.Error = "Yetersiz stok! Mevcut stok: " + urun.StokMiktari;
            return View();
        }

        urun.StokMiktari -= miktar;

        var hareket = new StokHareketi
        {
            UrunId = urunId,
            Tip = "Çıkış",
            Miktar = miktar,
            Tarih = DateTime.Now,
            Aciklama = aciklama
        };
        _db.StokHareketleri.Add(hareket);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}
