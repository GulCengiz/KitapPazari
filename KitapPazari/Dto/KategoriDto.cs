using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class KategoriDto
    {
        [Required(ErrorMessage = "Kategori adi zorunludur.")]
        [MaxLength(100, ErrorMessage = "Kategori adi en fazla 100 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(300, ErrorMessage = "Aciklama en fazla 300 karakter olabilir.")]
        public string? Aciklama { get; set; }
    }
}