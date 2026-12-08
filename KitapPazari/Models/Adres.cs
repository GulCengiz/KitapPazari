using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class Adres
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Baslik { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Sehir { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Ilce { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string AcikAdres { get; set; } = string.Empty;

        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; } = null!;

        public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();
    }
}
