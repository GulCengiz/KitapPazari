using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class Kitap
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Baslik { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ISBN { get; set; }

        public int YayinYili { get; set; }

        public int SayfaSayisi { get; set; }

        [MaxLength(1000)]
        public string? Aciklama { get; set; }

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; } = null!;

        public int YayineviId { get; set; }
        public Yayinevi Yayinevi { get; set; } = null!;

        public ICollection<KitapYazar> KitapYazarlar { get; set; } = new List<KitapYazar>();
        public ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
    }
}
