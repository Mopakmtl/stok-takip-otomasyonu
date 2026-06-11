using Microsoft.AspNetCore.Mvc;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class KullaniciController : Controller
{
    private readonly AppDbContext _db;

    public KullaniciController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string adSoyad, string email, string sifre)
    {
        if (_db.Kullanicilar.Any(k => k.Email == email))
        {
            ViewBag.Error = "Bu email zaten kayıtlı!";
            return View();
        }

        var kullanici = new Kullanici
        {
            AdSoyad = adSoyad,
            Email = email,
            Sifre = sifre,
            KayitTarihi = DateTime.Now
        };
        _db.Kullanicilar.Add(kullanici);
        _db.SaveChanges();

        HttpContext.Session.SetInt32("UserId", kullanici.Id);
        HttpContext.Session.SetString("UserAd", kullanici.AdSoyad);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string sifre)
    {
        var kullanici = _db.Kullanicilar.FirstOrDefault(k => k.Email == email && k.Sifre == sifre);
        if (kullanici == null)
        {
            ViewBag.Error = "Geçersiz email veya şifre!";
            return View();
        }

        HttpContext.Session.SetInt32("UserId", kullanici.Id);
        HttpContext.Session.SetString("UserAd", kullanici.AdSoyad);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
