using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class KullaniciDto
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [MaxLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [MaxLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta adresi girin.")]
        [MaxLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
        public string Eposta { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9+\s-]{10,20}$", ErrorMessage = "Telefon 10-20 karakter olmali, sadece rakam, bosluk, + ve - icerebilir.")]
        public string? Telefon { get; set; }
    }
}