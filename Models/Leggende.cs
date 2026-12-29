using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProgrammaLeggendeToscane.Models
{
    public class Leggende
    {
        public int Id {  get; set; }
        public string? DirectoryPath { get; set; }
        public string? NomePath { get; set; }
        [MaxLength(250)]
        public string Titolo { get; set; } = string.Empty;
        [Column(TypeName = "mediumtext")]
        public string Descrizione { get; set; } = string.Empty;
        [MaxLength(250)]
        public string? Username { get; set; }
        public DateTime? UltimaData { get; set; } = DateTime.Now;
        public string? Asccettata { get; set; } 
    }
}
