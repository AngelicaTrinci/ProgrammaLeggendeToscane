using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using ProgrammaLeggendeToscane.Models;
using ProgrammaLeggendeToscane.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ProgrammaLeggendeToscane.Pages.Account
{
    public class Reimposta_passwordModel : PageModel
    {
        private readonly AppDbContext _context;
        public Reimposta_passwordModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Inserire password")]
        [RegularExpression(@"^(?=.*[0-9].*[0-9])(?=.*[\p{P}\p{S}]).*$",
            ErrorMessage = "La password deve contenere almeno due cifre e un carattere speciale (es. !, @, #).")]
        [DataType(DataType.Password)]
        public string PasswordReimposta { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Conferma password")]
        [DataType(DataType.Password)]
        [Compare(nameof(PasswordReimposta), ErrorMessage = "Le due password non coincidono")]
        public string Conferma_passwordReimposta { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string? Token { get; set; }

        public bool LinkValido { get; private set; }

        private async Task<Utente?> CercaUtenteAsync()
        {
            if (string.IsNullOrWhiteSpace(Token))
                return null;

            string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Token)));
            var adesso = DateTime.UtcNow;
            return await _context.Utente.FirstOrDefaultAsync(u =>
                u.TokenRecupero == hash && u.ScadenzaToken > adesso);
        }

        public async Task OnGetAsync()
        {
            LinkValido = (await CercaUtenteAsync()) != null;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var utente = await CercaUtenteAsync();
            LinkValido = utente != null;
            if (utente == null || !ModelState.IsValid)
                return Page();

            var passwordHash = new PasswordHasher<Utente>().HashPassword(utente, PasswordReimposta);
            var adesso = DateTime.UtcNow;
            var aggiornati = await _context.Utente
                .Where(u => u.TokenRecupero == utente.TokenRecupero && u.ScadenzaToken > adesso)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(u => u.Password, passwordHash)
                    .SetProperty(u => u.TokenRecupero, (string?)null)
                    .SetProperty(u => u.ScadenzaToken, (DateTime?)null));

            if (aggiornati == 0)
            {
                LinkValido = false;
                return Page();
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Successo"] = "Password modificata correttamente.";
            return RedirectToPage("/Account/Login");
        }
    }
}
