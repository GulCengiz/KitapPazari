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
    public class IlanController : ControllerBase
    {
    //eklendi
        private readonly IRepository<Ilan> _ilanRepository;
        private readonly IRepository<Kitap> _kitapRepository;
        private readonly IRepository<Kullanici> _kullaniciRepository;
        private readonly IRepository<KitapDurumu> _durumRepository;
        private readonly IRepository<SiparisKalemi> _kalemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public IlanController(
            IRepository<Ilan> ilanRepository,
            IRepository<Kitap> kitapRepository,
            IRepository<Kullanici> kullaniciRepository,
            IRepository<KitapDurumu> durumRepository,
            IRepository<SiparisKalemi> kalemRepository,
            IUnitOfWork unitOfWork)
        {
            _ilanRepository = ilanRepository;
            _kitapRepository = kitapRepository;
            _kullaniciRepository = kullaniciRepository;
            _durumRepository = durumRepository;
            _kalemRepository = kalemRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Ilan
        // Arama/filtre: ?baslik=kurk ?kategoriId=1 ?durumId=1 ?saticiId=1
        //               ?minFiyat=10 ?maxFiyat=50 ?aktif=true
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? baslik,
            [FromQuery] int? kategoriId,
            [FromQuery] int? durumId,
            [FromQuery] int? saticiId,
            [FromQuery] decimal? minFiyat,
            [FromQuery] decimal? maxFiyat,
            [FromQuery] bool? aktif)
        {
            var sorgu = _ilanRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(baslik))
            {
                sorgu = sorgu.Where(i => i.Kitap.Baslik.Contains(baslik));
            }
            if (kategoriId.HasValue)
            {
                sorgu = sorgu.Where(i => i.Kitap.KategoriId == kategoriId.Value);
            }
            if (durumId.HasValue)
            {
                sorgu = sorgu.Where(i => i.DurumId == durumId.Value);
            }
            if (saticiId.HasValue)
            {
                sorgu = sorgu.Where(i => i.SaticiId == saticiId.Value);
            }
            if (minFiyat.HasValue)
            {
                sorgu = sorgu.Where(i => i.Fiyat >= minFiyat.Value);
            }
            if (maxFiyat.HasValue)
            {
                sorgu = sorgu.Where(i => i.Fiyat <= maxFiyat.Value);
            }
            if (aktif.HasValue)
            {
                sorgu = sorgu.Where(i => i.AktifMi == aktif.Value);
            }

            var liste = await sorgu
                .OrderByDescending(i => i.OlusturmaTarihi)
                .Select(i => new
                {
                    i.Id,
                    i.KitapId,
                    Kitap = i.Kitap.Baslik,
                    Kategori = i.Kitap.Kategori.Ad,
                    Durum = i.Durum.Ad,
                    Satici = i.Satici.Ad + " " + i.Satici.Soyad,
                    i.Fiyat,
                    i.Stok,
                    i.Aciklama,
                    i.AktifMi,
                    i.OlusturmaTarihi
                })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Ilan/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ilan = await _ilanRepository
                .GetAll(i => i.Id == id)
                .Select(i => new
                {
                    i.Id,
                    i.KitapId,
                    Kitap = i.Kitap.Baslik,
                    Kategori = i.Kitap.Kategori.Ad,
                    i.DurumId,
                    Durum = i.Durum.Ad,
                    i.SaticiId,
                    Satici = i.Satici.Ad + " " + i.Satici.Soyad,
                    i.Fiyat,
                    i.Stok,
                    i.Aciklama,
                    i.AktifMi,
                    i.OlusturmaTarihi
                })
                .FirstOrDefaultAsync();

            if (ilan == null)
            {
                return NotFound($"{id} numarali ilan bulunamadi.");
            }

            return Ok(ilan);
        }

        // POST: api/Ilan
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] IlanDto dto)
        {
            var hata = await IliskileriDogrulaAsync(dto);
            if (hata != null)
            {
                return BadRequest(hata);
            }

            var ilan = new Ilan
            {
                Fiyat = dto.Fiyat,
                Stok = dto.Stok,
                Aciklama = dto.Aciklama,
                AktifMi = dto.AktifMi,
                KitapId = dto.KitapId,
                SaticiId = dto.SaticiId,
                DurumId = dto.DurumId
            };

            await _ilanRepository.AddAsync(ilan);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = ilan.Id },
                new { ilan.Id, ilan.Fiyat, ilan.Stok, ilan.AktifMi });
        }

        // PUT: api/Ilan/1  (kitap ve satici degistirilemez)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] IlanDto dto)
        {
            var ilan = await _ilanRepository.GetByIdAsync(id);
            if (ilan == null)
            {
                return NotFound($"{id} numarali ilan bulunamadi.");
            }

            if (ilan.KitapId != dto.KitapId || ilan.SaticiId != dto.SaticiId)
            {
                return BadRequest("Ilanin kitabi ve saticisi degistirilemez.");
            }

            var hata = await IliskileriDogrulaAsync(dto);
            if (hata != null)
            {
                return BadRequest(hata);
            }

            ilan.Fiyat = dto.Fiyat;
            ilan.Stok = dto.Stok;
            ilan.Aciklama = dto.Aciklama;
            ilan.AktifMi = dto.AktifMi;
            ilan.DurumId = dto.DurumId;

            _ilanRepository.Update(ilan);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Ilan/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ilan = await _ilanRepository.GetByIdAsync(id);
            if (ilan == null)
            {
                return NotFound($"{id} numarali ilan bulunamadi.");
            }

            var siparisteVar = await _kalemRepository.GetAll().AnyAsync(k => k.IlanId == id);
            if (siparisteVar)
            {
                return BadRequest("Bu ilan siparislerde kullanilmis, silinemez. Bunun yerine aktifMi alanini false yaparak ilani kapatin.");
            }

            _ilanRepository.Delete(ilan);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // Kitap, satici ve durum var mi kontrolu. Sorun yoksa null doner.
        private async Task<string?> IliskileriDogrulaAsync(IlanDto dto)
        {
            if (!await _kitapRepository.GetAll().AnyAsync(k => k.Id == dto.KitapId))
            {
                return $"{dto.KitapId} numarali kitap bulunamadi.";
            }

            if (!await _kullaniciRepository.GetAll().AnyAsync(k => k.Id == dto.SaticiId))
            {
                return $"{dto.SaticiId} numarali satici (kullanici) bulunamadi.";
            }

            if (!await _durumRepository.GetAll().AnyAsync(d => d.Id == dto.DurumId))
            {
                return $"{dto.DurumId} numarali kitap durumu bulunamadi.";
            }

            return null;
        }
    }
}
