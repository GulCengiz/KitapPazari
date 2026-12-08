using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class YazarDto
    {
        [Required(ErrorMessage = "Yazar adi zorunludur.")]
        [MaxLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar soyadi zorunludur.")]
        [MaxLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Biyografi en fazla 1000 karakter olabilir.")]
        public string? Biyografi { get; set; }
    }
}