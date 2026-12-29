using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProgrammaLeggendeToscane.Models
{
    public class Utente
    {
        public int Id { get; set; }
        [MaxLength(250)]
        public required string Nome { get; set; }
        [MaxLength(250)]
        public required string Cognome { get; set; }
        [MaxLength(250)]
        public required string Email {  get; set; }
        [MaxLength(250)]
        public required string Password { get; set; }
        [MaxLength(250)]
        public string? PathImmagine { get; set; } = string.Empty;
        [MaxLength(250)]
        public string? NomeImmagine { get; set; } = string.Empty;
        public string? TokenRecupero { get; set; }
        public DateTime? ScadenzaToken { get; set; }
        public string? Amministratore { get; set; }
        public string? Moderatore { get; set; }
    }
}
