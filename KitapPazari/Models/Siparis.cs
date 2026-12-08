using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitapPazari.Models
{
    public class Siparis
    {
        public int Id { get; set; }

        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ToplamTutar { get; set; }

        [Required, MaxLength(30)]
        public string SiparisDurumu { get; set; } = "Beklemede";

        public int AliciId { get; set; }
        public Kullanici Alici { get; set; } = null!;

        public int AdresId { get; set; }
        public Adres Adres { get; set; } = null!;

        public ICollection<SiparisKalemi> SiparisKalemleri { get; set; } = new List<SiparisKalemi>();
    }
}