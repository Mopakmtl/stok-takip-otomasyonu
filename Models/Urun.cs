using System.ComponentModel.DataAnnotations;

namespace StokTakip.Models;

public class Urun
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur")]
    [Display(Name = "Ürün Adı")]
    public string Ad { get; set; }

    [Required(ErrorMessage = "Ürün kodu zorunludur")]
    [Display(Name = "Ürün Kodu")]
    public string Kod { get; set; }

    [Display(Name = "Stok Miktarı")]
    public int StokMiktari { get; set; } = 0;

    [Required(ErrorMessage = "Birim fiyat zorunludur")]
    [Display(Name = "Birim Fiyat")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
    public decimal BirimFiyat { get; set; }

    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public ICollection<StokHareketi> StokHareketleri { get; set; } = new List<StokHareketi>();
}
