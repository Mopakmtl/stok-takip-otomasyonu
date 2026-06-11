using Microsoft.EntityFrameworkCore;
using StokTakip.Models;

namespace StokTakip.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Urun> Urunler { get; set; }
    public DbSet<StokHareketi> StokHareketleri { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StokHareketi>()
            .HasOne(s => s.Urun)
            .WithMany(u => u.StokHareketleri)
            .HasForeignKey(s => s.UrunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
