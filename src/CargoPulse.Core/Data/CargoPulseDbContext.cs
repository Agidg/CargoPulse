using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CargoPulse.Core.Data;

public class CargoPulseDbContext(string veritabaniYolu) : DbContext
{
    public DbSet<Sube> Subeler => Set<Sube>();
    public DbSet<Kurye> Kuryeler => Set<Kurye>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<KargoBase> Kargolar => Set<KargoBase>();
    public DbSet<KargoHareketi> KargoHareketleri => Set<KargoHareketi>();
    public DbSet<AiAnalizKaydi> AiAnalizKayitlari => Set<AiAnalizKaydi>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={veritabaniYolu}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Sube>(e =>
        {
            e.ToTable("Subeler");
            e.HasKey(s => s.SubeId);
            e.Property(s => s.Ad).HasMaxLength(100);
            e.Property(s => s.Sehir).HasMaxLength(50);
        });

        model.Entity<Kurye>(e =>
        {
            e.ToTable("Kuryeler");
            e.HasKey(k => k.KuryeId);
            e.Property(k => k.AdSoyad).HasMaxLength(100);
            e.HasOne(k => k.Sube).WithMany().HasForeignKey(k => k.SubeId).OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<Musteri>(e =>
        {
            e.ToTable("Musteriler");
            e.HasKey(m => m.MusteriId);
            e.Property(m => m.AdSoyad).HasMaxLength(100);
        });

        // TPH (Table Per Hierarchy): üç kargo sınıfı tek "Kargolar" tablosunda durur,
        // hangi sınıfın üretileceğini "Tur" sütunu belirler.
        model.Entity<KargoBase>(e =>
        {
            e.ToTable("Kargolar");
            e.HasKey(k => k.KargoId);
            e.HasIndex(k => k.TakipKodu).IsUnique();
            e.Property(k => k.TakipKodu).HasMaxLength(20);

            // SQLite'ta decimal türü yoktur; sayısal sıralama bozulmasın diye REAL olarak saklanır.
            e.Property(k => k.AgirlikKg).HasConversion<double>();
            e.Property(k => k.Ucret).HasConversion<double>();

            e.HasDiscriminator(k => k.Tur)
                .HasValue<StandartKargo>(KargoTuru.Standart)
                .HasValue<EkspresKargo>(KargoTuru.Ekspres)
                .HasValue<IadeKargosu>(KargoTuru.Iade);

            // Restrict: kargosu olan şube, müşteri veya kurye silinemez.
            e.HasOne(k => k.Musteri).WithMany().HasForeignKey(k => k.MusteriId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.CikisSube).WithMany().HasForeignKey(k => k.CikisSubeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.VarisSube).WithMany().HasForeignKey(k => k.VarisSubeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.Kurye).WithMany().HasForeignKey(k => k.KuryeId).OnDelete(DeleteBehavior.Restrict);

            // Cascade: kargo silinince hareketleri ve analizleri de silinir.
            e.HasMany(k => k.Hareketler).WithOne().HasForeignKey(h => h.KargoId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(k => k.AiAnalizleri).WithOne().HasForeignKey(a => a.KargoId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<KargoHareketi>(e =>
        {
            e.ToTable("KargoHareketleri");
            e.HasKey(h => h.HareketId);
            e.HasOne(h => h.Sube).WithMany().HasForeignKey(h => h.SubeId).OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<AiAnalizKaydi>(e =>
        {
            e.ToTable("AiAnalizKayitlari");
            e.HasKey(a => a.AnalizId);
        });
    }
}
