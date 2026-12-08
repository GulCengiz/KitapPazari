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
    public class KullaniciController : ControllerBase
    {
        private readonly IRepository<Kullanici> _kullaniciRepository;
        private readonly IRepository<Adres> _adresRepository;
        private readonly IRepository<Ilan> _ilanRepository;
        private readonly IRepository<Siparis> _siparisRepository;
        private readonly IUnitOfWork _unitOfWork;

        public KullaniciController(
            IRepository<Kullanici> kullaniciRepository,
            IRepository<Adres> adresRepository,
            IRepository<Ilan> ilanRepository,
            IRepository<Siparis> siparisRepository,
            IUnitOfWork unitOfWork)
        {
            _kullaniciRepository = kullaniciRepository;
            _adresRepository = adresRepository;
            _ilanRepository = ilanRepository;
            _siparisRepository = siparisRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Kullanici  veya  api/Kullanici?ad=ayse  (ad veya soyada gore arama)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? ad)
        {
            var sorgu = _kullaniciRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(ad))
            {
                sorgu = sorgu.Where(k => k.Ad.Contains(ad) || k.Soyad.Contains(ad));
            }

            var liste = await sorgu
                .OrderBy(k => k.Ad).ThenBy(k => k.Soyad)
                .Select(k => new { k.Id, k.Ad, k.Soyad, k.Eposta, k.Telefon, k.KayitTarihi })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Kullanici/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kullanici = await _kullaniciRepository.GetByIdAsync(id);
            if (kullanici == null)
            {
                return NotFound($"{id} numarali kullanici bulunamadi.");
            }

            return Ok(new
            {
                kullanici.Id,
                kullanici.Ad,
                kullanici.Soyad,
                kullanici.Eposta,
                kullanici.Telefon,
                kullanici.KayitTarihi
            });
        }

        // GET: api/Kullanici/1/adresler
        [HttpGet("{id:int}/adresler")]
        public async Task<IActionResult> GetAdresler(int id)
        {
            var kullaniciVar = await _kullaniciRepository.GetAll().AnyAsync(k => k.Id == id);
            if (!kullaniciVar)
            {
                return NotFound($"{id} numarali kullanici bulunamadi.");
            }

            var adresler = await _adresRepository
                .GetAll(a => a.KullaniciId == id)
                .Select(a => new { a.Id, a.Baslik, a.Sehir, a.Ilce, a.AcikAdres })
                .ToListAsync();

            return Ok(adresler);
        }

        // GET: api/Kullanici/1/ilanlar  (kullanicinin verdigi ilanlar)
        [HttpGet("{id:int}/ilanlar")]
        public async Task<IActionResult> GetIlanlar(int id)
        {
            var kullaniciVar = await _kullaniciRepository.GetAll().AnyAsync(k => k.Id == id);
            if (!kullaniciVar)
            {
                return NotFound($"{id} numarali kullanici bulunamadi.");
            }

            var ilanlar = await _ilanRepository
                .GetAll(i => i.SaticiId == id)
                .Select(i => new
                {
                    i.Id,
                    Kitap = i.Kitap.Baslik,
                    i.Fiyat,
                    i.Stok,
                    i.AktifMi,
                    Durum = i.Durum.Ad
                })
                .ToListAsync();

            return Ok(ilanlar);
        }

        // POST: api/Kullanici
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KullaniciDto dto)
        {
            var epostaVar = await _kullaniciRepository.GetAll()
                .AnyAsync(k => k.Eposta == dto.Eposta);
            if (epostaVar)
            {
                return BadRequest("Bu e-posta ile kayitli bir kullanici zaten var.");
            }

            var kullanici = new Kullanici
            {
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Eposta = dto.Eposta,
                Telefon = dto.Telefon
            };

            await _kullaniciRepository.AddAsync(kullanici);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = kullanici.Id },
                new { kullanici.Id, kullanici.Ad, kullanici.Soyad, kullanici.Eposta });
        }

        // PUT: api/Kullanici/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] KullaniciDto dto)
        {
            var kullanici = await _kullaniciRepository.GetByIdAsync(id);
            if (kullanici == null)
            {
                return NotFound($"{id} numarali kullanici bulunamadi.");
            }

            var epostaVar = await _kullaniciRepository.GetAll()
                .AnyAsync(k => k.Eposta == dto.Eposta && k.Id != id);
            if (epostaVar)
            {
                return BadRequest("Bu e-posta baska bir kullanicida kayitli.");
            }

            kullanici.Ad = dto.Ad;
            kullanici.Soyad = dto.Soyad;
            kullanici.Eposta = dto.Eposta;
            kullanici.Telefon = dto.Telefon;

            _kullaniciRepository.Update(kullanici);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Kullanici/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kullanici = await _kullaniciRepository.GetByIdAsync(id);
            if (kullanici == null)
            {
                return NotFound($"{id} numarali kullanici bulunamadi.");
            }

            var ilanVar = await _ilanRepository.GetAll().AnyAsync(i => i.SaticiId == id);
            if (ilanVar)
            {
                return BadRequest("Bu kullanicinin satis ilanlari var, once ilanlari silin.");
            }

            var siparisVar = await _siparisRepository.GetAll().AnyAsync(s => s.AliciId == id);
            if (siparisVar)
            {
                return BadRequest("Bu kullanicinin siparisleri var, silinemez.");
            }

            // Kullanicinin adresleri veritabani tarafindan otomatik silinir.
            _kullaniciRepository.Delete(kullanici);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}