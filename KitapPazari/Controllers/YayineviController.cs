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
    public class YayineviController : ControllerBase
    {
        private readonly IRepository<Yayinevi> _yayineviRepository;
        private readonly IRepository<Kitap> _kitapRepository;
        private readonly IUnitOfWork _unitOfWork;

        public YayineviController(
            IRepository<Yayinevi> yayineviRepository,
            IRepository<Kitap> kitapRepository,
            IUnitOfWork unitOfWork)
        {
            _yayineviRepository = yayineviRepository;
            _kitapRepository = kitapRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Yayinevi  veya  api/Yayinevi?ad=yapi  (isme gore arama)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? ad)
        {
            var sorgu = _yayineviRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(ad))
            {
                sorgu = sorgu.Where(y => y.Ad.Contains(ad));
            }

            var liste = await sorgu
                .OrderBy(y => y.Ad)
                .Select(y => new { y.Id, y.Ad, y.WebSitesi })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Yayinevi/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var yayinevi = await _yayineviRepository.GetByIdAsync(id);
            if (yayinevi == null)
            {
                return NotFound($"{id} numarali yayinevi bulunamadi.");
            }

            return Ok(new { yayinevi.Id, yayinevi.Ad, yayinevi.WebSitesi });
        }

        // GET: api/Yayinevi/1/kitaplar  (yayinevinin kitaplari)
        [HttpGet("{id:int}/kitaplar")]
        public async Task<IActionResult> GetKitaplar(int id)
        {
            var yayinevi = await _yayineviRepository.GetByIdAsync(id);
            if (yayinevi == null)
            {
                return NotFound($"{id} numarali yayinevi bulunamadi.");
            }

            var kitaplar = await _kitapRepository
                .GetAll(k => k.YayineviId == id)
                .Select(k => new { k.Id, k.Baslik, k.ISBN, k.YayinYili, k.SayfaSayisi })
                .ToListAsync();

            return Ok(kitaplar);
        }

        // POST: api/Yayinevi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] YayineviDto dto)
        {
            var ayniAdVar = await _yayineviRepository.GetAll()
                .AnyAsync(y => y.Ad == dto.Ad);
            if (ayniAdVar)
            {
                return BadRequest("Bu isimde bir yayinevi zaten var.");
            }

            var yayinevi = new Yayinevi
            {
                Ad = dto.Ad,
                WebSitesi = dto.WebSitesi
            };

            await _yayineviRepository.AddAsync(yayinevi);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = yayinevi.Id },
                new { yayinevi.Id, yayinevi.Ad, yayinevi.WebSitesi });
        }

        // PUT: api/Yayinevi/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] YayineviDto dto)
        {
            var yayinevi = await _yayineviRepository.GetByIdAsync(id);
            if (yayinevi == null)
            {
                return NotFound($"{id} numarali yayinevi bulunamadi.");
            }

            var ayniAdVar = await _yayineviRepository.GetAll()
                .AnyAsync(y => y.Ad == dto.Ad && y.Id != id);
            if (ayniAdVar)
            {
                return BadRequest("Bu isimde baska bir yayinevi zaten var.");
            }

            yayinevi.Ad = dto.Ad;
            yayinevi.WebSitesi = dto.WebSitesi;

            _yayineviRepository.Update(yayinevi);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Yayinevi/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var yayinevi = await _yayineviRepository.GetByIdAsync(id);
            if (yayinevi == null)
            {
                return NotFound($"{id} numarali yayinevi bulunamadi.");
            }

            var kitapVar = await _kitapRepository.GetAll()
                .AnyAsync(k => k.YayineviId == id);
            if (kitapVar)
            {
                return BadRequest("Bu yayinevine bagli kitaplar var, once onlari silin veya tasiyin.");
            }

            _yayineviRepository.Delete(yayinevi);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}