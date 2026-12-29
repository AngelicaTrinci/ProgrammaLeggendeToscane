using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Models;

namespace ProgrammaLeggendeToscane.Pages
{
    public class RicercaModel : PageModel
    {
        private readonly AppDbContext _context;
        public List<Leggende> Risultati { get; set;  } = new List<Leggende>();
        public RicercaModel(AppDbContext context)
        {
            _context = context;
        }
        public async Task OnGetAsync(string? ricerca)
        {
            if(!string.IsNullOrWhiteSpace(ricerca))
            {
                Risultati = await _context.Leggende.Where(l => l.Titolo.Contains(ricerca) || l.Descrizione.Contains(ricerca)).ToListAsync();
            }
        }
    }
}
