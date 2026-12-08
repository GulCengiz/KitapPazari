using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class SiparisDurumDto
    {
        [Required(ErrorMessage = "Siparis durumu zorunludur.")]
        [MaxLength(30, ErrorMessage = "Durum en fazla 30 karakter olabilir.")]
        public string SiparisDurumu { get; set; } = string.Empty;
    }
}