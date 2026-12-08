using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class KitapDurumu
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Aciklama { get; set; }

        public ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
    }
}
