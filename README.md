# 📦 Stok Takip Otomasyonu

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core_9.0.15-512BD4?style=for-the-badge&logo=entity-framework&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap_5.3.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-0769AD?style=for-the-badge&logo=jquery&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

---

## 📋 Proje Adı ve Açıklaması

**Stok Takip Otomasyonu**, küçük ve orta ölçekli işletmelerin stok yönetimi ihtiyaçlarını karşılamak üzere geliştirilmiş, web tabanlı bir envanter yönetim sistemidir. Bu proje ile işletmeler ürünlerini kaydedebilir, stok giriş/çıkış hareketlerini takip edebilir ve kritik stok seviyelerinde uyarılarla anında aksiyon alabilir.

**Amaç:** Endüstriyel stok süreçlerini dijitalleştirerek hata payını azaltmak, anlık stok durumunu görselleştirmek ve raporlama imkânı sunmaktır.

**Kimler için:** Depo sorumluları, envanter yöneticileri, küçük işletme sahipleri ve üretim tesisleri.

---

## ✨ Özellikler

- ✅ **Kullanıcı Yönetimi** – Kayıt olma, giriş yapma, oturum yönetimi (Session tabanlı)
- ✅ **Ürün Yönetimi** – Ürün ekleme, düzenleme, silme ve detay görüntüleme
- ✅ **Stok Giriş İşlemleri** – Ürünlere stok ekleme, hareket kaydı otomatik oluşturma
- ✅ **Stok Çıkış İşlemleri** – Ürünlerden stok düşme, yetersiz stok kontrolü
- ✅ **Stok Hareket Geçmişi** – Tüm giriş/çıkış hareketlerinin tarihsel kaydı
- ✅ **Dashboard Paneli** – Toplam ürün sayısı, toplam stok, kritik stok uyarıları, son 10 hareket
- ✅ **Kritik Stok Uyarıları** – Stok seviyesi ≤ 10 olan ürünler için görsel uyarı (5 ve altı kritik, 6-10 düşük)
- ✅ **Responsive Tasarım** – Bootstrap 5 ile mobil uyumlu arayüz
- ✅ **Cyan Renk Teması** – Modern ve endüstriyel kullanıcı deneyimi

---

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Sürüm | Açıklama |
|-----------|-------|----------|
| **ASP.NET Core MVC** | 9.0 | Web uygulama çatısı (Model-View-Controller) |
| **Entity Framework Core** | 9.0.15 | ORM – Veritabanı işlemleri |
| **MySQL** | 8.0+ | Veritabanı yönetim sistemi |
| **MySql.EntityFrameworkCore** | 9.0.15 | MySQL veritabanı sağlayıcısı |
| **Bootstrap** | 5.3.3 | Önyüz tasarım kütüphanesi |
| **Bootstrap Icons** | 1.11.3 | İkon kütüphanesi |
| **jQuery** | 3.x | JavaScript kütüphanesi (doğrulama vb.) |
| **Session Yönetimi** | — | Kullanıcı oturumları için dağıtık bellek önbelleği |

---

## 🗄 Veritabanı Şeması (ERD)

### Tablo: `Kullanicilar`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `AdSoyad` | nvarchar | Kullanıcının adı ve soyadı |
| `Email` | nvarchar | E-posta adresi (benzersiz) |
| `Sifre` | nvarchar | Şifre (düz metin) |
| `KayitTarihi` | datetime | Kayıt tarihi |

### Tablo: `Urunler`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `Ad` | nvarchar | Ürün adı |
| `Kod` | nvarchar | Ürün kodu (benzersiz) |
| `StokMiktari` | int | Mevcut stok adedi |
| `BirimFiyat` | decimal(18,2) | Birim fiyat |
| `Aciklama` | nvarchar (nullable) | Ürün açıklaması |

### Tablo: `StokHareketleri`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `UrunId` | int (FK → Urunler.Id) | Ürün referansı |
| `Tip` | nvarchar | Hareket tipi ("Giriş" / "Çıkış") |
| `Miktar` | int | İşlem miktarı |
| `Tarih` | datetime | İşlem tarihi/saati |
| `Aciklama` | nvarchar (nullable) | İşlem açıklaması |

### İlişkiler

```
Kullanicilar 1 ── * (yönetici olarak, kod içinde ilişkilendirilmemiş)
Urunler     1 ── * StokHareketleri
StokHareketleri * ── 1 Urunler
```

---

## 🚀 Kurulum Adımları

### 1. Projeyi Clone'la

```bash
git clone https://github.com/Mopakmtl/stok-takip-otomasyonu.git
cd stok-takip-otomasyonu
```

### 2. MySQL'de Veritabanı Oluştur

```sql
CREATE DATABASE StokTakipDb;
```

### 3. Connection String'i Güncelle

`appsettings.json` dosyasını açın ve `ConnectionStrings.DefaultConnection` değerini kendi MySQL bilgilerinize göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StokTakipDb;User=root;Password=123456;"
  }
}
```

### 4. Migration'ları Çalıştır

Proje dizininde aşağıdaki komutları sırasıyla çalıştırın:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

> **Not:** `dotnet ef` aracı yüklü değilse `dotnet tool install --global dotnet-ef` ile yükleyebilirsiniz.

### 5. Projeyi Çalıştır

```bash
dotnet run
```

Uygulama varsayılan olarak `https://localhost:5001` adresinde çalışacaktır.

---

## 📁 Proje Yapısı

```
StokTakip/
│
├── Controllers/              # MVC Controller sınıfları
│   ├── HomeController.cs      # Dashboard, Privacy, Error
│   ├── KullaniciController.cs # Kayıt, Giriş, Çıkış işlemleri
│   ├── StokHareketiController.cs  # Stok giriş/çıkış yönetimi
│   └── UrunController.cs      # Ürün CRUD işlemleri
│
├── Data/                     # Veritabanı bağlamı
│   └── AppDbContext.cs        # DbContext ve ilişki tanımlamaları
│
├── Models/                   # Veritabanı modelleri
│   ├── ErrorViewModel.cs
│   ├── Kullanici.cs
│   ├── StokHareketi.cs
│   └── Urun.cs
│
├── Views/                    # Razor görünüm dosyaları
│   ├── Home/                 # Dashboard ve Privacy sayfaları
│   ├── Kullanici/            # Login ve Register sayfaları
│   ├── Shared/               # Layout, Error, Validation partial
│   ├── StokHareketi/         # Hareket listesi, StokGiriş, StokÇıkış
│   ├── Urun/                 # Ürün listeleme, ekleme, düzenleme
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
│
├── wwwroot/                  # Statik dosyalar
│   ├── css/                  # Özel CSS stilleri
│   ├── js/                   # JavaScript dosyaları
│   └── lib/                  # Kütüphaneler
│
├── appsettings.json          # Uygulama yapılandırması (connection string)
├── appsettings.Development.json # Geliştirme ortamı ayarları
├── Program.cs                # Uygulama giriş noktası ve servis kayıtları
├── StokTakip.csproj          # Proje dosyası (bağımlılıklar)
└── StokTakip.sln             # Çözüm dosyası
```

---

## 🌐 API / Controller Endpoint'leri

| HTTP Metot | Route | Controller | Action | Açıklama |
|------------|-------|------------|--------|----------|
| GET | `/` | Home | Index | Dashboard paneli |
| GET | `/Home/Privacy` | Home | Privacy | Gizlilik sayfası |
| GET | `/Home/Error` | Home | Error | Hata sayfası |
| GET | `/Urun` | Urun | Index | Tüm ürünleri listele |
| GET | `/Urun/Create` | Urun | Create | Yeni ürün ekleme formu |
| POST | `/Urun/Create` | Urun | Create | Yeni ürünü kaydet |
| GET | `/Urun/Edit/{id}` | Urun | Edit | Ürün düzenleme formu |
| POST | `/Urun/Edit` | Urun | Edit | Ürünü güncelle |
| GET | `/Urun/Delete/{id}` | Urun | Delete | Ürünü sil |
| GET | `/Urun/Details/{id}` | Urun | Details | Ürün detayı |
| GET | `/Kullanici/Register` | Kullanici | Register | Kayıt formu |
| POST | `/Kullanici/Register` | Kullanici | Register | Yeni kullanıcı kaydı |
| GET | `/Kullanici/Login` | Kullanici | Login | Giriş formu |
| POST | `/Kullanici/Login` | Kullanici | Login | Kullanıcı girişi |
| GET | `/Kullanici/Logout` | Kullanici | Logout | Oturum kapatma |
| GET | `/StokHareketi` | StokHareketi | Index | Tüm stok hareketlerini listele |
| GET | `/StokHareketi/StokGiris` | StokHareketi | StokGiris | Stok giriş formu |
| POST | `/StokHareketi/StokGiris` | StokHareketi | StokGiris | Stok girişi kaydet |
| GET | `/StokHareketi/StokCikis` | StokHareketi | StokCikis | Stok çıkış formu |
| POST | `/StokHareketi/StokCikis` | StokHareketi | StokCikis | Stok çıkışı kaydet |

---

## ⚙ İş Mantığı

### Stok Giriş Süreci
1. Kullanıcı, `StokGiris` sayfasından bir ürün seçer ve miktar girer.
2. `StokHareketiController.StokGiris` metodu, seçilen ürünün `StokMiktari` alanını girilen miktar kadar artırır.
3. Aynı anda bir `StokHareketi` kaydı oluşturulur (`Tip = "Giriş"`).
4. Kullanıcı, hareketler listesine yönlendirilir.

### Stok Çıkış Süreci
1. Kullanıcı, `StokCikis` sayfasından yalnızca stoğu > 0 olan ürünler arasından seçim yapar.
2. Girilen miktar, mevcut stok ile karşılaştırılır.
3. Eğer `miktar > StokMiktari` ise hata mesajı gösterilir ve işlem engellenir.
4. Stok yeterliyse, ürünün `StokMiktari` azaltılır ve `StokHareketi` kaydı (`Tip = "Çıkış"`) oluşturulur.

### Kritik Stok Uyarı Sistemi
- Dashboard'da stok miktarı ≤ 10 olan tüm ürünler listelenir.
- Stok miktarı ≤ 5 olan ürünler **"Kritik"**, 6-10 arası olanlar **"Düşük"** olarak işaretlenir.
- Bu sayede kullanıcı, stok seviyesi düşen ürünlere hızlıca müdahale edebilir.

### Session Tabanlı Kimlik Doğrulama
- Kullanıcı giriş yaptığında `UserId` ve `UserAd` session'a yazılır.
- Session süresi 30 dakikadır.
- Sayfa bazında oturum kontrolü `HttpContext.Session.GetInt32("UserId")` ile yapılır.

---

## 📸 Ekran Görüntüleri

> *Ekran görüntüleri yakında eklenecektir.*

### Dashboard Paneli
```
[Toplam Ürün: 12] [Toplam Stok: 450] [Kritik Stok: 3] [Değer: 450 TL]
─────────────────────────────────────────────────────────────────
│ Kritik Stok Uyarıları     │     Son Hareketler             │
│ ──────────────────────────│─────────────────────────────────│
│ Vida M5 - 3 adet (Kritik) │ 12.06.2026 - Vida M5 - Giriş 50│
│ Somun   - 2 adet (Kritik) │ 11.06.2026 - Civata - Çıkış 20 │
│ Pul     - 8 adet (Düşük)  │ 10.06.2026 - Somun  - Giriş 100│
└───────────────────────────┴─────────────────────────────────┘
```

---

## 📄 Lisans

Bu proje **MIT Lisansı** ile lisanslanmıştır. Detaylı bilgi için `LICENSE` dosyasına bakınız.

---

<p align="center">⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!</p>
