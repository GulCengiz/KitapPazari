using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Aciklama { get; set; }

        public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();
    }
}
