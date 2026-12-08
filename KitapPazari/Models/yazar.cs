using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class Yazar
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Soyad { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Biyografi { get; set; }

        public ICollection<KitapYazar> KitapYazarlar { get; set; } = new List<KitapYazar>();
    }
}
