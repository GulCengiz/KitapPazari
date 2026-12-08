using KitapPazari.Models;
using Microsoft.EntityFrameworkCore;

namespace KitapPazari.Data
{
    public class KitapPazariDbContext : DbContext
    {
        public KitapPazariDbContext(DbContextOptions<KitapPazariDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kategori> Kategoriler { get; set; } = null!;
        public DbSet<Yazar> Yazarlar { get; set; } = null!;
        public DbSet<Yayinevi> Yayinevleri { get; set; } = null!;
        public DbSet<Kitap> Kitaplar { get; set; } = null!;
        public DbSet<KitapYazar> KitapYazarlar { get; set; } = null!;
        public DbSet<Kullanici> Kullanicilar { get; set; } = null!;
        public DbSet<Adres> Adresler { get; set; } = null!;
        public DbSet<KitapDurumu> KitapDurumlari { get; set; } = null!;
        public DbSet<Ilan> Ilanlar { get; set; } = null!;
        public DbSet<Siparis> Siparisler { get; set; } = null!;
        public DbSet<SiparisKalemi> SiparisKalemleri { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Bir kullanıcının e-postası benzersiz olsun
            modelBuilder.Entity<Kullanici>()
                .HasIndex(k => k.Eposta)
                .IsUnique();

            // Silme kuralları: bağlı kayıt varken üst kaydı silmeyi engelle.
            // Bunu yazmazsak migration sırasında "multiple cascade paths" hatası alırız.
            modelBuilder.Entity<Kitap>()
                .HasOne(k => k.Kategori)
                .WithMany(c => c.Kitaplar)
                .HasForeignKey(k => k.KategoriId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Kitap>()
                .HasOne(k => k.Yayinevi)
                .WithMany(y => y.Kitaplar)
                .HasForeignKey(k => k.YayineviId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ilan>()
                .HasOne(i => i.Kitap)
                .WithMany(k => k.Ilanlar)
                .HasForeignKey(i => i.KitapId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ilan>()
                .HasOne(i => i.Satici)
                .WithMany(k => k.Ilanlar)
                .HasForeignKey(i => i.SaticiId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ilan>()
                .HasOne(i => i.Durum)
                .WithMany(d => d.Ilanlar)
                .HasForeignKey(i => i.DurumId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Siparis>()
                .HasOne(s => s.Alici)
                .WithMany(k => k.Siparisler)
                .HasForeignKey(s => s.AliciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Siparis>()
                .HasOne(s => s.Adres)
                .WithMany(a => a.Siparisler)
                .HasForeignKey(s => s.AdresId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SiparisKalemi>()
                .HasOne(sk => sk.Ilan)
                .WithMany(i => i.SiparisKalemleri)
                .HasForeignKey(sk => sk.IlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Hazır veri: kitap durumları veritabanı oluşurken kendiliğinden eklenir
            modelBuilder.Entity<KitapDurumu>().HasData(
                new KitapDurumu { Id = 1, Ad = "Yeni", Aciklama = "Hic kullanilmamis" },
                new KitapDurumu { Id = 2, Ad = "Cok Iyi", Aciklama = "Cok az kullanilmis" },
                new KitapDurumu { Id = 3, Ad = "Iyi", Aciklama = "Kullanilmis ama saglam" },
                new KitapDurumu { Id = 4, Ad = "Yipranmis", Aciklama = "Belirgin yipranma var" }
            );
        }
    }
}
