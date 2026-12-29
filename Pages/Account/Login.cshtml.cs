using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Models;
using ProgrammaLeggendeToscane.Pages.Services;
namespace ProgrammaLeggendeToscane.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;
        private autenticazioneService _autenticazioneService;
        public LoginModel(AppDbContext context, autenticazioneService autenticazioneService)
        {
            _context = context;
            _autenticazioneService = autenticazioneService;
        }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Controllo la validtà dei dati inseriti
            if (!ModelState.IsValid)
                return Page();
            // Recupero utente dal db
            var utente = await _context.Utente.FirstOrDefaultAsync(u => u.Email == Email);

            // Controllo esistenza utente
            if(utente == null)
            {
                ModelState.AddModelError("", "L\' utente non è presente fra i registrati");
                return Page();
            }

            // Verifica password
            var hasher = new PasswordHasher<Utente>();

            var risultato = hasher.VerifyHashedPassword(utente, utente.Password, Password);

            if(risultato == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Email o password errati");
                return Page();
            }

            await _autenticazioneService.AccediAsync(HttpContext, utente);
            // Reindirizzamento alla home
            return RedirectToPage("/Index");
        }
    }
}
