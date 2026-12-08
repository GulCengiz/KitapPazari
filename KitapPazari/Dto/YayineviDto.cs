using System.ComponentModel.DataAnnotations;

namespace KitapPazari.Dto
{
    public class YayineviDto
    {
        [Required(ErrorMessage = "Yayinevi adi zorunludur.")]
        [MaxLength(150, ErrorMessage = "Ad en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Web sitesi en fazla 200 karakter olabilir.")]
        [Url(ErrorMessage = "Gecerli bir web adresi girin (ornek: https://site.com).")]
        public string? WebSitesi { get; set; }
    }
}