using System.ComponentModel.DataAnnotations;

namespace StokTakip.Models;

public class StokHareketi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün seçimi zorunludur")]
    [Display(Name = "Ürün")]
    public int UrunId { get; set; }

    [Required(ErrorMessage = "İşlem tipi zorunludur")]
    [Display(Name = "İşlem Tipi")]
    public string Tip { get; set; }

    [Required(ErrorMessage = "Miktar zorunludur")]
    [Range(1, int.MaxValue, ErrorMessage = "Miktar 1'den büyük olmalıdır")]
    [Display(Name = "Miktar")]
    public int Miktar { get; set; }

    [Display(Name = "Tarih")]
    public DateTime Tarih { get; set; } = DateTime.Now;

    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public Urun Urun { get; set; }
}
