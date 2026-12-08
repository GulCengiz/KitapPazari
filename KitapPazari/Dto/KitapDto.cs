using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class KitapDto
    {
        [Required(ErrorMessage = "Kitap basligi zorunludur.")]
        [MaxLength(200, ErrorMessage = "Baslik en fazla 200 karakter olabilir.")]
        public string Baslik { get; set; } = string.Empty;

        [MaxLength(20, ErrorMessage = "ISBN en fazla 20 karakter olabilir.")]
        public string? ISBN { get; set; }

        [Range(1000, 2100, ErrorMessage = "Yayin yili 1000 ile 2100 arasinda olmalidir.")]
        public int YayinYili { get; set; }

        [Range(1, 10000, ErrorMessage = "Sayfa sayisi 1 ile 10000 arasinda olmalidir.")]
        public int SayfaSayisi { get; set; }

        [MaxLength(1000, ErrorMessage = "Aciklama en fazla 1000 karakter olabilir.")]
        public string? Aciklama { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir kategori numarasi girin.")]
        public int KategoriId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir yayinevi numarasi girin.")]
        public int YayineviId { get; set; }

        [MinLength(1, ErrorMessage = "En az bir yazar numarasi girin.")]
        public List<int> YazarIdler { get; set; } = new List<int>();
    }
}