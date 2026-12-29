using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Models;
using Microsoft.AspNetCore.Authorization;
namespace ProgrammaLeggendeToscane.Controllers
{
    [ApiController]
    [Route("api/utenti")]
    public class UtentiController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UtentiController(AppDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IEnumerable<Utente>>> GetUtente(int id)
        {
            var utente = await _context.Utente.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
            if (utente == null)
                return NotFound();
            return Ok(utente);
        }
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> ModificaUtente(int id, [FromBody] Utente dati)
        {
            var utente = await _context.Utente.FindAsync(id);
            if (utente == null)
                return NotFound();
            string nome = Helper.NormalizzaNome(dati.Nome);
            string cognome = Helper.NormalizzaNome(dati.Cognome);
            utente.Nome = nome;
            utente.Cognome = cognome;
            utente.Email = dati.Email;
            utente.NomeImmagine = dati.NomeImmagine;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
