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
    public class KitapDurumuController : ControllerBase
    {
        private readonly IRepository<KitapDurumu> _durumRepository;
        private readonly IRepository<Ilan> _ilanRepository;
        private readonly IUnitOfWork _unitOfWork;

        public KitapDurumuController(
            IRepository<KitapDurumu> durumRepository,
            IRepository<Ilan> ilanRepository,
            IUnitOfWork unitOfWork)
        {
            _durumRepository = durumRepository;
            _ilanRepository = ilanRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/KitapDurumu  veya  api/KitapDurumu?ad=iyi
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? ad)
        {
            var sorgu = _durumRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(ad))
            {
                sorgu = sorgu.Where(d => d.Ad.Contains(ad));
            }

            var liste = await sorgu
                .OrderBy(d => d.Id)
                .Select(d => new { d.Id, d.Ad, d.Aciklama })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/KitapDurumu/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var durum = await _durumRepository.GetByIdAsync(id);
            if (durum == null)
            {
                return NotFound($"{id} numarali kitap durumu bulunamadi.");
            }

            return Ok(new { durum.Id, durum.Ad, durum.Aciklama });
        }

        // POST: api/KitapDurumu
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KitapDurumuDto dto)
        {
            var ayniAdVar = await _durumRepository.GetAll().AnyAsync(d => d.Ad == dto.Ad);
            if (ayniAdVar)
            {
                return BadRequest("Bu isimde bir kitap durumu zaten var.");
            }

            var durum = new KitapDurumu { Ad = dto.Ad, Aciklama = dto.Aciklama };

            await _durumRepository.AddAsync(durum);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = durum.Id },
                new { durum.Id, durum.Ad, durum.Aciklama });
        }

        // PUT: api/KitapDurumu/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] KitapDurumuDto dto)
        {
            var durum = await _durumRepository.GetByIdAsync(id);
            if (durum == null)
            {
                return NotFound($"{id} numarali kitap durumu bulunamadi.");
            }

            var ayniAdVar = await _durumRepository.GetAll()
                .AnyAsync(d => d.Ad == dto.Ad && d.Id != id);
            if (ayniAdVar)
            {
                return BadRequest("Bu isimde baska bir kitap durumu zaten var.");
            }

            durum.Ad = dto.Ad;
            durum.Aciklama = dto.Aciklama;

            _durumRepository.Update(durum);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/KitapDurumu/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var durum = await _durumRepository.GetByIdAsync(id);
            if (durum == null)
            {
                return NotFound($"{id} numarali kitap durumu bulunamadi.");
            }

            var ilanVar = await _ilanRepository.GetAll().AnyAsync(i => i.DurumId == id);
            if (ilanVar)
            {
                return BadRequest("Bu durumu kullanan ilanlar var, silinemez.");
            }

            _durumRepository.Delete(durum);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}