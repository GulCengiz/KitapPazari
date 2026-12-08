using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitapPazari.Models
{
    public class Ilan
    {
        public int Id { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyat { get; set; }

        public int Stok { get; set; }

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public int KitapId { get; set; }
        public Kitap Kitap { get; set; } = null!;

        public int SaticiId { get; set; }
        public Kullanici Satici { get; set; } = null!;

        public int DurumId { get; set; }
        public KitapDurumu Durum { get; set; } = null!;

        public ICollection<SiparisKalemi> SiparisKalemleri { get; set; } = new List<SiparisKalemi>();
    }
}
