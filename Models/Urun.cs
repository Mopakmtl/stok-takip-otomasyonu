namespace StokTakip.Models;

public class Urun
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public string Kod { get; set; }
    public int StokMiktari { get; set; }
    public decimal BirimFiyat { get; set; }
    public string? Aciklama { get; set; }
}
