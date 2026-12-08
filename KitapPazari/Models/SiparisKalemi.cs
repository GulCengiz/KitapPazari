using System.ComponentModel.DataAnnotations.Schema;

namespace KitapPazari.Models
{
    public class SiparisKalemi
    {
        public int Id { get; set; }

        public int Adet { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BirimFiyat { get; set; }

        public int SiparisId { get; set; }
        public Siparis Siparis { get; set; } = null!;

        public int IlanId { get; set; }
        public Ilan Ilan { get; set; } = null!;
    }
}
