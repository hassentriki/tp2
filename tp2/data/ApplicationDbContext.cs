using Microsoft.EntityFrameworkCore;
using tp2.Models;
namespace tp2.data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Les entités (DbSet) seront ajoutées dans la Partie 2.
        public DbSet<CategoryVoiture> CategoriesVoitures { get; set; }
        public DbSet<Voiture> Voitures { get; set; }
    }

}
