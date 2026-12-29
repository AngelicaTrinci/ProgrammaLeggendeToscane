using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProgrammaLeggendeToscane.Data;
using ProgrammaLeggendeToscane.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ProgrammaLeggendeToscane.Pages.Account
{
    public class Recupera_passwordModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Email vuota")]
        [EmailAddress(ErrorMessage = "Inserisci un indirizzo email valido")]
        public string Email { get; set; } = string.Empty;

        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        public void OnGet()
        {
        }
        public Recupera_passwordModel(
            AppDbContext context,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
        }
        public async Task<IActionResult> OnPostAsync()
        {
            // Controllo se i dati sono validi
            if(!ModelState.IsValid)
            {
                return Page();
            }

            // Recupero l'utente
            var utente = await _context.Utente.FirstOrDefaultAsync(u => u.Email == Email.Trim());
            if(utente != null)
            {
                // Generazione del token
                string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                // Generazione hash del token
                string tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

                // Recupero URL del sito
                string baseUrl = _configuration["Sito:BaseUrl"] ?? throw new InvalidOperationException("URL non configurato");

                string link = $"{baseUrl.TrimEnd('/')}/Account/Reimposta_password?token={token}";

                // Composizione del messaggio
                string messaggio = $"Ciao {utente.Nome} {utente.Cognome}, \n\n" +
                    "Hai richiesto il recupero della password. \n\n" +
                    "Clicca sul seguente link per impostare una nuova password: \n\n" +
                    link +
                    "\n\n Il link sarà valido per 30 minuti";
                try
                {
                    await _emailService.InviaEmailAsync(utente.Email, "Recupero password", messaggio);
                }
                catch (Exception ex) when (ex is MailKit.ProtocolException or MailKit.CommandException
                    or MailKit.Security.AuthenticationException or IOException or System.Net.Sockets.SocketException or TimeoutException)
                {
                    return ConfermaRichiesta();
                }
                utente.TokenRecupero = tokenHash;
                utente.ScadenzaToken = DateTime.UtcNow.AddMinutes(30);
                await _context.SaveChangesAsync();
            }
            return ConfermaRichiesta();
        }

        private IActionResult ConfermaRichiesta()
        {
            TempData["Successo"] = "Richiesta ricevuta. Se l'indirizzo è registrato, controlla la posta e lo spam. Se non ricevi il messaggio, riprova tra qualche minuto.";
            return Page();
        }
    }
}
