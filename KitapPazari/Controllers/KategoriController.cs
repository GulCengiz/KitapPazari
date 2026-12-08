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
    public class KategoriController : ControllerBase
    {
        private readonly IRepository<Kategori> _kategoriRepository;
        private readonly IRepository<Kitap> _kitapRepository;
        private readonly IUnitOfWork _unitOfWork;

        public KategoriController(
            IRepository<Kategori> kategoriRepository,
            IRepository<Kitap> kitapRepository,
            IUnitOfWork unitOfWork)
        {
            _kategoriRepository = kategoriRepository;
            _kitapRepository = kitapRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Kategori  veya  api/Kategori?ad=rom  (isme gore arama)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? ad)
        {
            var sorgu = _kategoriRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(ad))
            {
                sorgu = sorgu.Where(k => k.Ad.Contains(ad));
            }

            var liste = await sorgu
                .OrderBy(k => k.Ad)
                .Select(k => new { k.Id, k.Ad, k.Aciklama })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Kategori/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kategori = await _kategoriRepository.GetByIdAsync(id);
            if (kategori == null)
            {
                return NotFound($"{id} numarali kategori bulunamadi.");
            }

            return Ok(new { kategori.Id, kategori.Ad, kategori.Aciklama });
        }

        // GET: api/Kategori/1/kitaplar  (iliskili kayitlari listeleme)
        [HttpGet("{id:int}/kitaplar")]
        public async Task<IActionResult> GetKitaplar(int id)
        {
            var kategori = await _kategoriRepository.GetByIdAsync(id);
            if (kategori == null)
            {
                return NotFound($"{id} numarali kategori bulunamadi.");
            }

            var kitaplar = await _kitapRepository
                .GetAll(k => k.KategoriId == id)
                .Select(k => new { k.Id, k.Baslik, k.ISBN, k.YayinYili, k.SayfaSayisi })
                .ToListAsync();

            return Ok(kitaplar);
        }

        // POST: api/Kategori
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KategoriDto dto)
        {
            var ayniAdVar = await _kategoriRepository.GetAll()
                .AnyAsync(k => k.Ad == dto.Ad);
            if (ayniAdVar)
            {
                return BadRequest("Bu isimde bir kategori zaten var.");
            }

            var kategori = new Kategori
            {
                Ad = dto.Ad,
                Aciklama = dto.Aciklama
            };

            await _kategoriRepository.AddAsync(kategori);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = kategori.Id },
                new { kategori.Id, kategori.Ad, kategori.Aciklama });
        }

        // PUT: api/Kategori/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] KategoriDto dto)
        {
            var kategori = await _kategoriRepository.GetByIdAsync(id);
            if (kategori == null)
            {
                return NotFound($"{id} numarali kategori bulunamadi.");
            }

            var ayniAdVar = await _kategoriRepository.GetAll()
                .AnyAsync(k => k.Ad == dto.Ad && k.Id != id);
            if (ayniAdVar)
            {
                return BadRequest("Bu isimde baska bir kategori zaten var.");
            }

            kategori.Ad = dto.Ad;
            kategori.Aciklama = dto.Aciklama;

            _kategoriRepository.Update(kategori);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Kategori/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _kategoriRepository.GetByIdAsync(id);
            if (kategori == null)
            {
                return NotFound($"{id} numarali kategori bulunamadi.");
            }

            var kitapVar = await _kitapRepository.GetAll()
                .AnyAsync(k => k.KategoriId == id);
            if (kitapVar)
            {
                return BadRequest("Bu kategoriye bagli kitaplar var, once onlari silin veya tasiyin.");
            }

            _kategoriRepository.Delete(kategori);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}