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
    public class SiparisController : ControllerBase
    {
        private static readonly string[] GecerliDurumlar =
            { "Beklemede", "Hazirlaniyor", "Kargoda", "Teslim Edildi", "Iptal" };

        private readonly IRepository<Siparis> _siparisRepository;
        private readonly IRepository<Kullanici> _kullaniciRepository;
        private readonly IRepository<Adres> _adresRepository;
        private readonly IRepository<Ilan> _ilanRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SiparisController(
            IRepository<Siparis> siparisRepository,
            IRepository<Kullanici> kullaniciRepository,
            IRepository<Adres> adresRepository,
            IRepository<Ilan> ilanRepository,
            IUnitOfWork unitOfWork)
        {
            _siparisRepository = siparisRepository;
            _kullaniciRepository = kullaniciRepository;
            _adresRepository = adresRepository;
            _ilanRepository = ilanRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/Siparis  ?aliciId=2  ?durum=Beklemede  (filtreleme)
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? aliciId,
            [FromQuery] string? durum)
        {
            var sorgu = _siparisRepository.GetAll();

            if (aliciId.HasValue)
            {
                sorgu = sorgu.Where(s => s.AliciId == aliciId.Value);
            }
            if (!string.IsNullOrWhiteSpace(durum))
            {
                sorgu = sorgu.Where(s => s.SiparisDurumu == durum);
            }

            var liste = await sorgu
                .OrderByDescending(s => s.SiparisTarihi)
                .Select(s => new
                {
                    s.Id,
                    s.SiparisTarihi,
                    s.ToplamTutar,
                    s.SiparisDurumu,
                    s.AliciId,
                    Alici = s.Alici.Ad + " " + s.Alici.Soyad
                })
                .ToListAsync();

            return Ok(liste);
        }

        // GET: api/Siparis/1  (kalemleriyle birlikte)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var siparis = await _siparisRepository
                .GetAll(s => s.Id == id)
                .Select(s => new
                {
                    s.Id,
                    s.SiparisTarihi,
                    s.ToplamTutar,
                    s.SiparisDurumu,
                    Alici = s.Alici.Ad + " " + s.Alici.Soyad,
                    Adres = s.Adres.Baslik + " - " + s.Adres.Sehir + "/" + s.Adres.Ilce,
                    Kalemler = s.SiparisKalemleri.Select(k => new
                    {
                        k.Id,
                        k.IlanId,
                        Kitap = k.Ilan.Kitap.Baslik,
                        k.Adet,
                        k.BirimFiyat,
                        AraToplam = k.Adet * k.BirimFiyat
                    })
                })
                .FirstOrDefaultAsync();

            if (siparis == null)
            {
                return NotFound($"{id} numarali siparis bulunamadi.");
            }

            return Ok(siparis);
        }

        // GET: api/Siparis/1/kalemler  (siparisin kalemleri)
        [HttpGet("{id:int}/kalemler")]
        public async Task<IActionResult> GetKalemler(int id)
        {
            var siparisVar = await _siparisRepository.GetAll().AnyAsync(s => s.Id == id);
            if (!siparisVar)
            {
                return NotFound($"{id} numarali siparis bulunamadi.");
            }

            var kalemler = await _siparisRepository
                .GetAll(s => s.Id == id)
                .SelectMany(s => s.SiparisKalemleri)
                .Select(k => new
                {
                    k.Id,
                    k.IlanId,
                    Kitap = k.Ilan.Kitap.Baslik,
                    Satici = k.Ilan.Satici.Ad + " " + k.Ilan.Satici.Soyad,
                    k.Adet,
                    k.BirimFiyat,
                    AraToplam = k.Adet * k.BirimFiyat
                })
                .ToListAsync();

            return Ok(kalemler);
        }

        // POST: api/Siparis
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SiparisDto dto)
        {
            var aliciVar = await _kullaniciRepository.GetAll().AnyAsync(k => k.Id == dto.AliciId);
            if (!aliciVar)
            {
                return BadRequest($"{dto.AliciId} numarali kullanici bulunamadi.");
            }

            var adres = await _adresRepository.GetByIdAsync(dto.AdresId);
            if (adres == null)
            {
                return BadRequest($"{dto.AdresId} numarali adres bulunamadi.");
            }
            if (adres.KullaniciId != dto.AliciId)
            {
                return BadRequest("Bu adres siparisi veren kullaniciya ait degil.");
            }

            // Ayni ilan birden fazla satirda gelirse adetleri topla
            var gruplar = dto.Kalemler
                .GroupBy(k => k.IlanId)
                .Select(g => new { IlanId = g.Key, Adet = g.Sum(x => x.Adet) })
                .ToList();
            var ilanIdler = gruplar.Select(g => g.IlanId).ToList();

            var ilanlar = await _ilanRepository
                .GetAll(i => ilanIdler.Contains(i.Id))
                .Include(i => i.Kitap)
                .ToListAsync();

            if (ilanlar.Count != ilanIdler.Count)
            {
                return BadRequest("Siparisteki ilanlardan biri veya birkaci bulunamadi.");
            }

            // 1. tur: hicbir sey degistirmeden butun kurallari kontrol et
            foreach (var g in gruplar)
            {
                var ilan = ilanlar.First(i => i.Id == g.IlanId);

                if (!ilan.AktifMi)
                {
                    return BadRequest($"'{ilan.Kitap.Baslik}' ilani aktif degil.");
                }
                if (ilan.SaticiId == dto.AliciId)
                {
                    return BadRequest("Kendi ilaninizdan siparis veremezsiniz.");
                }
                if (ilan.Stok < g.Adet)
                {
                    return BadRequest($"'{ilan.Kitap.Baslik}' icin yeterli stok yok. Mevcut stok: {ilan.Stok}");
                }
            }

            // 2. tur: siparisi olustur, fiyati ilandan al, stogu dus
            var siparis = new Siparis
            {
                AliciId = dto.AliciId,
                AdresId = dto.AdresId
            };

            decimal toplam = 0;
            foreach (var g in gruplar)
            {
                var ilan = ilanlar.First(i => i.Id == g.IlanId);

                siparis.SiparisKalemleri.Add(new SiparisKalemi
                {
                    IlanId = ilan.Id,
                    Adet = g.Adet,
                    BirimFiyat = ilan.Fiyat
                });

                toplam += ilan.Fiyat * g.Adet;

                ilan.Stok -= g.Adet;
                if (ilan.Stok == 0)
                {
                    ilan.AktifMi = false;
                }
            }
            siparis.ToplamTutar = toplam;

            // Siparis, kalemler ve stok dususu tek seferde kaydedilir
            await _siparisRepository.AddAsync(siparis);
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetById), new { id = siparis.Id },
                new { siparis.Id, siparis.ToplamTutar, siparis.SiparisDurumu });
        }

        // PUT: api/Siparis/1/durum  (siparis durumunu guncelle)
        [HttpPut("{id:int}/durum")]
        public async Task<IActionResult> DurumGuncelle(int id, [FromBody] SiparisDurumDto dto)
        {
            var siparis = await _siparisRepository
                .GetAll()
                .Include(s => s.SiparisKalemleri)
                    .ThenInclude(k => k.Ilan)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (siparis == null)
            {
                return NotFound($"{id} numarali siparis bulunamadi.");
            }

            var yeniDurum = GecerliDurumlar.FirstOrDefault(d =>
                string.Equals(d, dto.SiparisDurumu, StringComparison.OrdinalIgnoreCase));
            if (yeniDurum == null)
            {
                return BadRequest("Gecersiz durum. Gecerli durumlar: " + string.Join(", ", GecerliDurumlar));
            }

            if (siparis.SiparisDurumu == "Iptal" || siparis.SiparisDurumu == "Teslim Edildi")
            {
                return BadRequest($"'{siparis.SiparisDurumu}' durumundaki siparisin durumu degistirilemez.");
            }

            // Iptal edilirse stoklar geri gelir ve ilanlar tekrar satisa acilir
            if (yeniDurum == "Iptal")
            {
                foreach (var kalem in siparis.SiparisKalemleri)
                {
                    kalem.Ilan.Stok += kalem.Adet;
                    kalem.Ilan.AktifMi = true;
                }
            }

            siparis.SiparisDurumu = yeniDurum;

            // Nesneler zaten takip edildigi icin Update cagirmaya gerek yok
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Siparis/1  (sadece iptal edilmis siparisler silinir)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var siparis = await _siparisRepository.GetByIdAsync(id);
            if (siparis == null)
            {
                return NotFound($"{id} numarali siparis bulunamadi.");
            }

            if (siparis.SiparisDurumu != "Iptal")
            {
                return BadRequest("Sadece iptal edilmis siparisler silinebilir. Once durumunu Iptal yapin.");
            }

            // Siparisin kalemlerini veritabani otomatik siler.
            _siparisRepository.Delete(siparis);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}