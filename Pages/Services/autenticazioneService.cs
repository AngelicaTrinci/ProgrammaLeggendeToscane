using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ProgrammaLeggendeToscane.Models;
using System.Security.Claims;

namespace ProgrammaLeggendeToscane.Pages.Services
{
    public class autenticazioneService
    {
        public async Task AccediAsync(HttpContext httpContext, Utente utente)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, utente.Id.ToString()),
                new Claim(ClaimTypes.Name, utente.Nome),
                new Claim(ClaimTypes.Surname, utente.Cognome),
                new Claim(ClaimTypes.Email, utente.Email),
                new Claim("NomeImmagine", utente.NomeImmagine ?? "")
            };

            // Creazione dell'identità
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme 
            );

            // Creazione dell'utente autenticato
            var principal = new ClaimsPrincipal(identity);

            // Autenticazione tramite cookie
            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );
        }
    }
}
