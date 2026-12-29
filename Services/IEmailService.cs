namespace ProgrammaLeggendeToscane.Services
{
    public interface IEmailService
    {

        Task InviaEmailAsync(
            string destinatario,
            string oggetto,
            string messaggio
        );
    }
}
