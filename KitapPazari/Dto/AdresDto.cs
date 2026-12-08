using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class AdresDto
    {
        [Required(ErrorMessage = "Adres basligi zorunludur (ornek: Ev, Is).")]
        [MaxLength(50, ErrorMessage = "Baslik en fazla 50 karakter olabilir.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sehir zorunludur.")]
        [MaxLength(50, ErrorMessage = "Sehir en fazla 50 karakter olabilir.")]
        public string Sehir { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ilce zorunludur.")]
        [MaxLength(50, ErrorMessage = "Ilce en fazla 50 karakter olabilir.")]
        public string Ilce { get; set; } = string.Empty;

        [Required(ErrorMessage = "Acik adres zorunludur.")]
        [MaxLength(300, ErrorMessage = "Acik adres en fazla 300 karakter olabilir.")]
        public string AcikAdres { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir kullanici numarasi girin.")]
        public int KullaniciId { get; set; }
    }
}