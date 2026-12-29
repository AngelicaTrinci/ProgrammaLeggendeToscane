using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Models;
using Microsoft.AspNetCore.Authorization;
using ProgrammaLeggendeToscane.DTOs;
using SixLabors.ImageSharp;
using Ganss.Xss;
namespace ProgrammaLeggendeToscane.Controllers
{
    [ApiController]
    [Route("api/leggende")]
    public class LeggendeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly HtmlSanitizer _sanitizer = new();
        private readonly string _percorso;
        private readonly string _cartella;
        public LeggendeController(AppDbContext context, IConfiguration configuration, IWebHostEnvironment environment)
        {
            _context = context;
            _percorso = configuration["Percorsi:ImmaginiLeggende"] ?? "/images/leggende";
            _cartella = Path.Combine(environment.WebRootPath, _percorso.TrimStart('/'));
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Leggende>>> GetLeggende([FromQuery] string? ricerca)
        {
            var query = _context.Leggende.AsNoTracking();
            if(!string.IsNullOrWhiteSpace(ricerca))
            {
                query = query.Where(l => l.Titolo.Contains(ricerca) || l.Descrizione.Contains(ricerca));
            }
            var leggende = await query.ToListAsync();
            return Ok(leggende);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IEnumerable<Leggende>>> GetLeggenda(int id)
        {
            var leggenda = await _context.Leggende.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
            if (leggenda == null)
                return NotFound();
            return Ok(leggenda);
        }
        [Authorize]
        [HttpPost]
        [Consumes("application/json")]
        public async Task<ActionResult<Leggende>> PostLeggenda([FromBody] LeggendaFormDto dto)
        {
            string? username = User.Identity?.Name;
            var leggenda = new Leggende
            {
                Titolo = dto.Titolo,
                Descrizione = _sanitizer.Sanitize(dto.Descrizione),
                DirectoryPath = dto.DirectoryPath,
                NomePath = dto.NomePath,
                UltimaData = DateTime.Now,
                Username = username
            };
            _context.Leggende.Add(leggenda);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLeggenda), new { id = leggenda.Id }, null);
        }
        [Authorize]
        [HttpPut("{id:int}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ModificaLeggenda(int id, [FromBody] LeggendaFormDto dto)
        {
            string? username = User.Identity?.Name;
            var legRec = await _context.Leggende.FindAsync(id);
            if (legRec == null)
                return NotFound();
            legRec.Titolo = dto.Titolo;
            legRec.Descrizione = _sanitizer.Sanitize(dto.Descrizione);
            legRec.DirectoryPath = dto.DirectoryPath;
            legRec.NomePath = dto.NomePath;
            legRec.Username = username;
            legRec.UltimaData = DateTime.Now;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [Authorize]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Leggende>> InserisciConImmagine([FromForm] LeggendaFormDto dto, IFormFile immagine)
        {
            if (!await SalvaImmagine(dto, immagine)) return BadRequest("Immagine non valida");
            try { return await PostLeggenda(dto); }
            catch
            {
                System.IO.File.Delete(Path.Combine(_cartella, dto.NomePath!));
                throw;
            }
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ModificaConImmagine(int id, [FromForm] LeggendaFormDto dto, IFormFile immagine)
        {
            if (!await SalvaImmagine(dto, immagine)) return BadRequest("Immagine non valida");
            var salvata = false;
            try
            {
                var risultato = await ModificaLeggenda(id, dto);
                salvata = risultato is NoContentResult;
                return risultato;
            }
            finally
            {
                if (!salvata) System.IO.File.Delete(Path.Combine(_cartella, dto.NomePath!));
            }
        }

        private async Task<bool> SalvaImmagine(LeggendaFormDto dto, IFormFile immagine)
        {
            if (immagine.Length is <= 0 or > 5242880) return false;
            using var stream = immagine.OpenReadStream();
            string? estensione;
            try
            {
                var info = await Image.IdentifyAsync(stream);
                estensione = info.Metadata.DecodedImageFormat?.Name.ToUpperInvariant() switch
                {
                    "JPEG" => ".jpg",
                    "PNG" => ".png",
                    "WEBP" => ".webp",
                    _ => null
                };
            }
            catch (Exception ex) when (ex is UnknownImageFormatException or InvalidImageContentException)
            {
                return false;
            }
            if (estensione == null) return false;
            Directory.CreateDirectory(_cartella);
            dto.DirectoryPath = _percorso;
            dto.NomePath = Guid.NewGuid() + estensione;
            var path = Path.Combine(_cartella, dto.NomePath);
            await using var file = System.IO.File.Create(path);
            await immagine.CopyToAsync(file);
            return true;
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> CancellaLeggenda(int id)
        {
            var leggenda = await _context.Leggende.FindAsync(id);
            if (leggenda == null)
                return NotFound();
            _context.Leggende.Remove(leggenda);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
