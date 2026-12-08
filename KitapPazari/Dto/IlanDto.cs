using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class IlanDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir kitap numarasi girin.")]
        public int KitapId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir satici numarasi girin.")]
        public int SaticiId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir kitap durumu numarasi girin.")]
        public int DurumId { get; set; }

        [Range(0.01, 100000, ErrorMessage = "Fiyat 0.01 ile 100000 arasinda olmalidir.")]
        public decimal Fiyat { get; set; }

        [Range(0, 10000, ErrorMessage = "Stok 0 ile 10000 arasinda olmalidir.")]
        public int Stok { get; set; }

        [MaxLength(500, ErrorMessage = "Aciklama en fazla 500 karakter olabilir.")]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}