using System.ComponentModel.DataAnnotations;
namespace ProgrammaLeggendeToscane.DTOs
{
    public class LeggendaFormDto
    {
        [Required(ErrorMessage = "Inserire il titolo")]
        [MaxLength(250)]
        public string Titolo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inserire la descrizione")]
        [MaxLength(250)]
        public string Descrizione { get; set; } = string.Empty;

        public string? DirectoryPath { get; set; }
        public string? NomePath { get; set; }
    }
}
