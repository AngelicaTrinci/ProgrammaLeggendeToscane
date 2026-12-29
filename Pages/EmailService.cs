using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using ProgrammaLeggendeToscane.Services;
namespace ProgrammaLeggendeToscane.Pages
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }
        public async Task InviaEmailAsync(
            string destinatario,
            string oggetto,
            string messaggio
        )
        {
            // Recupero configurazione SMTP
            string host = _configuration["Smtp:Host"] ?? throw new InvalidOperationException("Host SMTP assente");
            int porta = _configuration.GetValue<int>("Smtp:Port");
            string email = _configuration["Smtp:Email"] ?? throw new InvalidOperationException("Email assente");
            string password = _configuration["Smtp:Password"] ?? throw new InvalidOperationException("Password assente");
            string nomeMittente = "Leggende Metropolitane";
            // Creazione della email
            var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress(nomeMittente, email));
            mail.To.Add(MailboxAddress.Parse(destinatario));
            mail.Subject = oggetto;
            mail.Body = new TextPart("plain")
            {
                Text = messaggio
            };
            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(host, porta, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(email, password);
                await client.SendAsync(mail);
            }
            catch (Exception ex) when (ex is ProtocolException or CommandException or AuthenticationException
                or IOException or System.Net.Sockets.SocketException or TimeoutException)
            {
                _logger.LogError(ex, "Invio email non riuscito");
                throw;
            }
            finally
            {
                if(client.IsConnected)
                {
                    try
                    {
                        // Disconnessione
                        await client.DisconnectAsync(true);
                    }
                    catch(Exception e)
                    {
                        _logger.LogWarning(e, "Errore durante la disconnessione SMTP");
                    }
                }
            }
        }
    }
}
