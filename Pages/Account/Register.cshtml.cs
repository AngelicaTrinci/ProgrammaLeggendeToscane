using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Models;
using ProgrammaLeggendeToscane.Pages.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;

namespace ProgrammaLeggendeToscane.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private autenticazioneService _autenticazioneService;
        private IWebHostEnvironment _environment;
        public RegisterModel(AppDbContext context, IConfiguration configuration, autenticazioneService autenticazioneService, IWebHostEnvironment environment)
        {
            _context = context;
            _configuration = configuration;
            _autenticazioneService = autenticazioneService;
            _environment = environment;
        }

        [BindProperty]
        [Required(ErrorMessage = "Inserisci il nome")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^[\p{L}\p{M} '’-]+$",
            ErrorMessage = "Il nome contiene caratteri non validi")]
        public string Nome { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Inserisci il cognome")]
        [DataType(DataType.Text)]
        [RegularExpression(@"^[\p{L}\p{M} '’-]+$",
            ErrorMessage = "Il cognome contiene caratteri non validi")]
        public string Cognome { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Inserisci l'indirizzo email")]
        [EmailAddress(ErrorMessage = "Inserisci un indirizzo email valido")]
        public string Email {  get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Inserisci la password")]
        [RegularExpression(@"^(?=.*[0-9].*[0-9])(?=.*[\p{P}\p{S}]).*$",
            ErrorMessage = "La password deve contenere almeno due cifre e un carattere speciale (es. !, @, #).")]
        [DataType(DataType.Text)]
        public string Password {  get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Conferma la password")]
        [DataType(DataType.Text)]
        [Compare(nameof(Password), ErrorMessage = "Le due password non coincidono")]
        public string Conferma_Password {  get; set; } = string.Empty;

        [BindProperty]
        public IFormFile? Immagine { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string? pathImmagine = null;
            string? nomeImmagine = null;

            // Controllo la validità dei dati inseriti
            if(!ModelState.IsValid)
                return Page();

            // Controllo che non ci sia già registrato a questa email
            // Quindi prima recupero l'utente
            bool esiste = await _context.Utente.AnyAsync(u => u.Email == Email);
            if(esiste)
            {
                ModelState.AddModelError("", "L\'utente è già registrato. Fare il recupera password");
                return Page();
            }
            if (Immagine is { Length: > 0 } immagine)
            {
                if (immagine.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(Immagine), "L'immagine non può superare i 5 MB.");
                    return Page();
                }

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
                    estensione = null;
                }

                if (estensione == null)
                {
                    ModelState.AddModelError(nameof(Immagine), "Formato immagine non valido. Seleziona un file JPEG, PNG o WebP.");
                    return Page();
                }

                pathImmagine = _configuration["Percorsi:ImmaginiUtente"] ?? throw new InvalidOperationException("Percorso non trovato");
                nomeImmagine = Guid.NewGuid() + estensione;
                string cartella = Path.Combine(_environment.WebRootPath, pathImmagine.TrimStart('/'));
                Directory.CreateDirectory(cartella);
                await using var destinazione = System.IO.File.Create(Path.Combine(cartella, nomeImmagine));
                await immagine.CopyToAsync(destinazione);
            }

            // Registro il nuovo utente
            var utente2 = new Utente
            {
                Nome = Nome.Trim(),
                Cognome = Cognome.Trim(),
                Email = Email.Trim(),
                Password = "",
                PathImmagine = pathImmagine,
                NomeImmagine = nomeImmagine
            };

            // Generazione hash password
            var hasher = new PasswordHasher<Utente>();
            utente2.Password = hasher.HashPassword(utente2, Password);

            // Inserimento nel database
            _context.Utente.Add(utente2);
            
            await _context.SaveChangesAsync();
            // Faccio la parte della autenticazione
            await _autenticazioneService.AccediAsync(HttpContext, utente2);
            // Reindirizzamento alla home
            return RedirectToPage("/Index");
        }
    }
}
