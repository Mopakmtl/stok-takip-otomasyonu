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
        ViewBag.Urunler = _db.Urunler.OrderBy(u => u.Ad).ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult StokGiris(int urunId, int miktar, string? aciklama)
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

        TempData["Success"] = $"{miktar} adet {urun.Ad} stoğa eklendi. Yeni stok: {urun.StokMiktari}";
        return RedirectToAction("Index");
    }

    public IActionResult StokCikis()
    {
        ViewBag.Urunler = _db.Urunler.Where(u => u.StokMiktari > 0).OrderBy(u => u.Ad).ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult StokCikis(int urunId, int miktar, string? aciklama)
    {
        var urun = _db.Urunler.Find(urunId);
        if (urun == null) return NotFound();

        if (urun.StokMiktari < miktar)
        {
            ViewBag.Urunler = _db.Urunler.Where(u => u.StokMiktari > 0).OrderBy(u => u.Ad).ToList();
            ViewBag.Error = $"Yetersiz stok! {urun.Ad} için mevcut stok: {urun.StokMiktari}, talep edilen: {miktar}";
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

        TempData["Success"] = $"{miktar} adet {urun.Ad} stoktan çıkarıldı. Kalan stok: {urun.StokMiktari}";
        return RedirectToAction("Index");
    }
}
