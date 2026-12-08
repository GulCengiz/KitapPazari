using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class SiparisKalemDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir ilan numarasi girin.")]
        public int IlanId { get; set; }

        [Range(1, 1000, ErrorMessage = "Adet 1 ile 1000 arasinda olmalidir.")]
        public int Adet { get; set; }
    }

    public class SiparisDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir alici numarasi girin.")]
        public int AliciId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Gecerli bir adres numarasi girin.")]
        public int AdresId { get; set; }

        [MinLength(1, ErrorMessage = "Siparise en az bir kitap eklemelisiniz.")]
        public List<SiparisKalemDto> Kalemler { get; set; } = new List<SiparisKalemDto>();
    }
}