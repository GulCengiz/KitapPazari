using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Models
{
    public class Yayinevi
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? WebSitesi { get; set; }

        public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();
    }
}
