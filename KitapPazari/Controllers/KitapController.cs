using KitapPazari.Dto;
using KitapPazari.Models;
using KitapPazari.RepositoryPattern;
using KitapPazari.UnitOfWorkPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KitapPazari.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitapController : ControllerBase
    {
        private readonly IRepository<Kitap> _kitapRepository;
        private readonly IRepository<Kategori> _kategoriRepository;
        private readonly IRepository<Yayinevi> _yayineviRepository;
        private readonly IRepository<Yazar> _yazarRepository;
        private readonly IRepository<KitapYazar> _kitapYazarRepository;
        private readonly IRepository<Ilan> _ilanRepository;
        private readonly IUnitOfWork _unitOfWork;

        public KitapController(
            IRepository<Kitap> kitapRepository,
            IRepository<Kategori> kategoriRepository,
            IRepository<Yayinevi> yayineviRepository,
            IRepository<Yazar> yazarRepository,
            IRepository<KitapYazar> kitapYazarRepository,
            IRepository<Ilan> ilanRepository,
            IUnitOfWork unitOfWork)
        {
            _kitapRepository = kitapRepository;
            _kategoriRepository = kategoriRepository;
            _yayineviRepository = yayineviRepository;
            _yazarRepository = yazarRepository;
            _kitapYazarRepository = kitapYazarRepository;
            _ilanRepository = ilanRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Kitap
        // Arama ve filtre: ?baslik=kurk  ?kategoriId=1  ?yayineviId=1  ?yazarId=1
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? baslik,
            [FromQuery] int? kategoriId,
            [FromQuery] int? yayineviId,
            [FromQuery] int? yazarId)
        {
            var sorgu = _kitapRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(baslik))
            {
                sorgu = sorgu.Where(k => k.Baslik.Contains(baslik));
            }
            if (kategoriId.HasValue)
            {
                sorgu = sorgu.Where(k => k.KategoriId == kategoriId.Value);
            }
            if (yayineviId.HasValue)
            {
                sorgu = sorgu.Where(k => k.YayineviId == yayineviId.Value);
            }
            if (yazarId.HasValue)
            {
                sorgu = sorgu.Where(k => k.KitapYazarlar.Any(ky => ky.YazarId == yazarId.Value));
            }

            var liste = await sorgu
                .OrderBy(k => k.Baslik)
                .Select(k => new
                {
                    k.Id,
                    k.Baslik,
                    k.ISBN,
                    k.YayinYili,
                    k.SayfaSayisi,
                    k.Aciklama,
                    Kategori = k.Kategori.Ad,
                    Yayinevi = k.Yayinevi.Ad,
                    Yazarlar = k.KitapYazarlar.Select(ky => ky.Yazar.Ad + " " + ky.Yazar.Soyad)
                })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Kitap/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kitap = await _kitapRepository
                .GetAll(k => k.Id == id)
                .Select(k => new
                {
                    k.Id,
                    k.Baslik,
                    k.ISBN,
                    k.YayinYili,
                    k.SayfaSayisi,
                    k.Aciklama,
                    k.KategoriId,
                    Kategori = k.Kategori.Ad,
                    k.YayineviId,
                    Yayinevi = k.Yayinevi.Ad,
                    Yazarlar = k.KitapYazarlar.Select(ky => ky.Yazar.Ad + " " + ky.Yazar.Soyad)
                })
                .FirstOrDefaultAsync();

            if (kitap == null)
            {
                return NotFound($"{id} numarali kitap bulunamadi.");
            }

            return Ok(kitap);
        }

        // GET: api/Kitap/1/ilanlar  (kitabin satis ilanlari)
        [HttpGet("{id:int}/ilanlar")]
        public async Task<IActionResult> GetIlanlar(int id)
        {
            var kitapVar = await _kitapRepository.GetAll().AnyAsync(k => k.Id == id);
            if (!kitapVar)
            {
                return NotFound($"{id} numarali kitap bulunamadi.");
            }

            var ilanlar = await _ilanRepository
                .GetAll(i => i.KitapId == id)
                .Select(i => new
                {
                    i.Id,
                    i.Fiyat,
                    i.Stok,
                    i.AktifMi,
                    Durum = i.Durum.Ad,
                    Satici = i.Satici.Ad + " " + i.Satici.Soyad
                })
                .ToListAsync();

            return Ok(ilanlar);
        }

        // POST: api/Kitap
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KitapDto dto)
        {
            var hata = await IliskileriDogrulaAsync(dto, 0);
            if (hata != null)
            {
                return BadRequest(hata);
            }

            var yazarIdler = dto.YazarIdler.Distinct().ToList();

            var kitap = new Kitap
            {
                Baslik = dto.Baslik,
                ISBN = dto.ISBN,
                YayinYili = dto.YayinYili,
                SayfaSayisi = dto.SayfaSayisi,
                Aciklama = dto.Aciklama,
                KategoriId = dto.KategoriId,
                YayineviId = dto.YayineviId,
                KitapYazarlar = yazarIdler
                    .Select(yazarId => new KitapYazar { YazarId = yazarId })
                    .ToList()
            };

            await _kitapRepository.AddAsync(kitap);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = kitap.Id },
                new { kitap.Id, kitap.Baslik });
        }

        // PUT: api/Kitap/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] KitapDto dto)
        {
            var kitap = await _kitapRepository
                .GetAll()
                .Include(k => k.KitapYazarlar)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (kitap == null)
            {
                return NotFound($"{id} numarali kitap bulunamadi.");
            }

            var hata = await IliskileriDogrulaAsync(dto, id);
            if (hata != null)
            {
                return BadRequest(hata);
            }

            kitap.Baslik = dto.Baslik;
            kitap.ISBN = dto.ISBN;
            kitap.YayinYili = dto.YayinYili;
            kitap.SayfaSayisi = dto.SayfaSayisi;
            kitap.Aciklama = dto.Aciklama;
            kitap.KategoriId = dto.KategoriId;
            kitap.YayineviId = dto.YayineviId;

            // Yazar listesini guncelle: sadece degisenleri sil / ekle
            var yeniIdler = dto.YazarIdler.Distinct().ToList();
            var mevcutIdler = kitap.KitapYazarlar.Select(ky => ky.YazarId).ToList();

            var silinecekler = kitap.KitapYazarlar
                .Where(ky => !yeniIdler.Contains(ky.YazarId))
                .ToList();
            foreach (var ky in silinecekler)
            {
                _kitapYazarRepository.Delete(ky);
            }

            foreach (var yazarId in yeniIdler.Where(y => !mevcutIdler.Contains(y)))
            {
                await _kitapYazarRepository.AddAsync(
                    new KitapYazar { KitapId = kitap.Id, YazarId = yazarId });
            }

            _kitapRepository.Update(kitap);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Kitap/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kitap = await _kitapRepository.GetByIdAsync(id);
            if (kitap == null)
            {
                return NotFound($"{id} numarali kitap bulunamadi.");
            }

            var ilanVar = await _ilanRepository.GetAll().AnyAsync(i => i.KitapId == id);
            if (ilanVar)
            {
                return BadRequest("Bu kitaba ait satis ilanlari var, once ilanlari silin.");
            }

            _kitapRepository.Delete(kitap);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // Kategori, yayinevi, yazarlar ve ISBN kontrolu. Sorun yoksa null doner.
        private async Task<string?> IliskileriDogrulaAsync(KitapDto dto, int haricKitapId)
        {
            var kategoriVar = await _kategoriRepository.GetAll()
                .AnyAsync(c => c.Id == dto.KategoriId);
            if (!kategoriVar)
            {
                return $"{dto.KategoriId} numarali kategori bulunamadi.";
            }

            var yayineviVar = await _yayineviRepository.GetAll()
                .AnyAsync(y => y.Id == dto.YayineviId);
            if (!yayineviVar)
            {
                return $"{dto.YayineviId} numarali yayinevi bulunamadi.";
            }

            var yazarIdler = dto.YazarIdler.Distinct().ToList();
            var bulunanYazarSayisi = await _yazarRepository
                .GetAll(y => yazarIdler.Contains(y.Id))
                .CountAsync();
            if (bulunanYazarSayisi != yazarIdler.Count)
            {
                return "Gonderilen yazar numaralarindan biri veya birkaci bulunamadi.";
            }

            if (!string.IsNullOrWhiteSpace(dto.ISBN))
            {
                var ayniIsbnVar = await _kitapRepository.GetAll()
                    .AnyAsync(k => k.ISBN == dto.ISBN && k.Id != haricKitapId);
                if (ayniIsbnVar)
                {
                    return "Bu ISBN ile kayitli baska bir kitap var.";
                }
            }

            return null;
        }
    }
}