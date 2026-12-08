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
    public class AdresController : ControllerBase
    {
        private readonly IRepository<Adres> _adresRepository;
        private readonly IRepository<Kullanici> _kullaniciRepository;
        private readonly IRepository<Siparis> _siparisRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AdresController(
            IRepository<Adres> adresRepository,
            IRepository<Kullanici> kullaniciRepository,
            IRepository<Siparis> siparisRepository,
            IUnitOfWork unitOfWork)
        {
            _adresRepository = adresRepository;
            _kullaniciRepository = kullaniciRepository;
            _siparisRepository = siparisRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Adres  ?kullaniciId=2  ?sehir=ankara  (filtreleme)
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? kullaniciId,
            [FromQuery] string? sehir)
        {
            var sorgu = _adresRepository.GetAll();

            if (kullaniciId.HasValue)
            {
                sorgu = sorgu.Where(a => a.KullaniciId == kullaniciId.Value);
            }
            if (!string.IsNullOrWhiteSpace(sehir))
            {
                sorgu = sorgu.Where(a => a.Sehir.Contains(sehir));
            }

            var liste = await sorgu
                .OrderBy(a => a.Id)
                .Select(a => new
                {
                    a.Id,
                    a.Baslik,
                    a.Sehir,
                    a.Ilce,
                    a.AcikAdres,
                    a.KullaniciId,
                    Kullanici = a.Kullanici.Ad + " " + a.Kullanici.Soyad
                })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Adres/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var adres = await _adresRepository
                .GetAll(a => a.Id == id)
                .Select(a => new
                {
                    a.Id,
                    a.Baslik,
                    a.Sehir,
                    a.Ilce,
                    a.AcikAdres,
                    a.KullaniciId,
                    Kullanici = a.Kullanici.Ad + " " + a.Kullanici.Soyad
                })
                .FirstOrDefaultAsync();

            if (adres == null)
            {
                return NotFound($"{id} numarali adres bulunamadi.");
            }

            return Ok(adres);
        }

        // POST: api/Adres
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AdresDto dto)
        {
            var kullaniciVar = await _kullaniciRepository.GetAll()
                .AnyAsync(k => k.Id == dto.KullaniciId);
            if (!kullaniciVar)
            {
                return BadRequest($"{dto.KullaniciId} numarali kullanici bulunamadi.");
            }

            var adres = new Adres
            {
                Baslik = dto.Baslik,
                Sehir = dto.Sehir,
                Ilce = dto.Ilce,
                AcikAdres = dto.AcikAdres,
                KullaniciId = dto.KullaniciId
            };

            await _adresRepository.AddAsync(adres);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = adres.Id },
                new { adres.Id, adres.Baslik, adres.Sehir, adres.Ilce });
        }

        // PUT: api/Adres/1  (adresin sahibi degistirilemez)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AdresDto dto)
        {
            var adres = await _adresRepository.GetByIdAsync(id);
            if (adres == null)
            {
                return NotFound($"{id} numarali adres bulunamadi.");
            }

            if (adres.KullaniciId != dto.KullaniciId)
            {
                return BadRequest("Adresin sahibi degistirilemez.");
            }

            adres.Baslik = dto.Baslik;
            adres.Sehir = dto.Sehir;
            adres.Ilce = dto.Ilce;
            adres.AcikAdres = dto.AcikAdres;

            _adresRepository.Update(adres);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Adres/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var adres = await _adresRepository.GetByIdAsync(id);
            if (adres == null)
            {
                return NotFound($"{id} numarali adres bulunamadi.");
            }

            var siparisVar = await _siparisRepository.GetAll().AnyAsync(s => s.AdresId == id);
            if (siparisVar)
            {
                return BadRequest("Bu adresle verilmis siparisler var, silinemez.");
            }

            _adresRepository.Delete(adres);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}