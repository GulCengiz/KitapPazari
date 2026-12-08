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
    public class YazarController : ControllerBase
    {
        private readonly IRepository<Yazar> _yazarRepository;
        private readonly IRepository<KitapYazar> _kitapYazarRepository;
        private readonly IUnitOfWork _unitOfWork;

        public YazarController(
            IRepository<Yazar> yazarRepository,
            IRepository<KitapYazar> kitapYazarRepository,
            IUnitOfWork unitOfWork)
        {
            _yazarRepository = yazarRepository;
            _kitapYazarRepository = kitapYazarRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Yazar  veya  api/Yazar?ad=sabah  (ad veya soyada gore arama)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? ad)
        {
            var sorgu = _yazarRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(ad))
            {
                sorgu = sorgu.Where(y => y.Ad.Contains(ad) || y.Soyad.Contains(ad));
            }

            var liste = await sorgu
                .OrderBy(y => y.Ad).ThenBy(y => y.Soyad)
                .Select(y => new { y.Id, y.Ad, y.Soyad, y.Biyografi })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Yazar/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var yazar = await _yazarRepository.GetByIdAsync(id);
            if (yazar == null)
            {
                return NotFound($"{id} numarali yazar bulunamadi.");
            }

            return Ok(new { yazar.Id, yazar.Ad, yazar.Soyad, yazar.Biyografi });
        }

        // GET: api/Yazar/1/kitaplar  (yazarin kitaplari - ara tablo uzerinden)
        [HttpGet("{id:int}/kitaplar")]
        public async Task<IActionResult> GetKitaplar(int id)
        {
            var yazar = await _yazarRepository.GetByIdAsync(id);
            if (yazar == null)
            {
                return NotFound($"{id} numarali yazar bulunamadi.");
            }

            var kitaplar = await _kitapYazarRepository
                .GetAll(ky => ky.YazarId == id)
                .Select(ky => new
                {
                    ky.Kitap.Id,
                    ky.Kitap.Baslik,
                    ky.Kitap.ISBN,
                    ky.Kitap.YayinYili
                })
                .ToListAsync();

            return Ok(kitaplar);
        }

        // POST: api/Yazar
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] YazarDto dto)
        {
            var ayniYazarVar = await _yazarRepository.GetAll()
                .AnyAsync(y => y.Ad == dto.Ad && y.Soyad == dto.Soyad);
            if (ayniYazarVar)
            {
                return BadRequest("Bu isimde bir yazar zaten var.");
            }

            var yazar = new Yazar
            {
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Biyografi = dto.Biyografi
            };

            await _yazarRepository.AddAsync(yazar);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = yazar.Id },
                new { yazar.Id, yazar.Ad, yazar.Soyad, yazar.Biyografi });
        }

        // PUT: api/Yazar/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] YazarDto dto)
        {
            var yazar = await _yazarRepository.GetByIdAsync(id);
            if (yazar == null)
            {
                return NotFound($"{id} numarali yazar bulunamadi.");
            }

            var ayniYazarVar = await _yazarRepository.GetAll()
                .AnyAsync(y => y.Ad == dto.Ad && y.Soyad == dto.Soyad && y.Id != id);
            if (ayniYazarVar)
            {
                return BadRequest("Bu isimde baska bir yazar zaten var.");
            }

            yazar.Ad = dto.Ad;
            yazar.Soyad = dto.Soyad;
            yazar.Biyografi = dto.Biyografi;

            _yazarRepository.Update(yazar);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Yazar/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var yazar = await _yazarRepository.GetByIdAsync(id);
            if (yazar == null)
            {
                return NotFound($"{id} numarali yazar bulunamadi.");
            }

            // Yazar silinince KitapYazar ara tablosundaki baglantilari
            // veritabani otomatik siler (kitaplar silinmez).
            _yazarRepository.Delete(yazar);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}