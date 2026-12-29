using Microsoft.EntityFrameworkCore;
using ProgrammaLeggendeToscane.Models;
namespace ProgrammaLeggendeToscane.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 

        }
        public DbSet<Utente> Utente { get; set; } = null!;
        public DbSet<Leggende> Leggende { get; set; } = null!;
    }
}
