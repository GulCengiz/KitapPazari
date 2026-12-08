using Microsoft.EntityFrameworkCore;

namespace KitapPazari.Models
{
    [PrimaryKey(nameof(KitapId), nameof(YazarId))]
    public class KitapYazar
    {
        public int KitapId { get; set; }
        public Kitap Kitap { get; set; } = null!;

        public int YazarId { get; set; }
        public Yazar Yazar { get; set; } = null!;
    }
}