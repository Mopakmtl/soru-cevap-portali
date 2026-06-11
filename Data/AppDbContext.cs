using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Soru> Sorular { get; set; }
    public DbSet<Cevap> Cevaplar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Soru>()
            .HasOne(s => s.Kullanici)
            .WithMany()
            .HasForeignKey(s => s.KullaniciId);

        modelBuilder.Entity<Cevap>()
            .HasOne(c => c.Soru)
            .WithMany(s => s.Cevaplar)
            .HasForeignKey(c => c.SoruId);

        modelBuilder.Entity<Cevap>()
            .HasOne(c => c.Kullanici)
            .WithMany()
            .HasForeignKey(c => c.KullaniciId);
    }
}
