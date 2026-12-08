using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class KitapDurumuDto
    {
        [Required(ErrorMessage = "Durum adi zorunludur.")]
        [MaxLength(50, ErrorMessage = "Durum adi en fazla 50 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Aciklama en fazla 200 karakter olabilir.")]
        public string? Aciklama { get; set; }
    }
}