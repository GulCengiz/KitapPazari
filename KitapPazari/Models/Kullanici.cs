using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Soyad { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Eposta { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefon { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public ICollection<Adres> Adresler { get; set; } = new List<Adres>();
        public ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
        public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();
    }
}
