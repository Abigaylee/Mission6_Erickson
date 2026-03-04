
using Microsoft.EntityFrameworkCore;

namespace Mission6_Erickson.Models
{
    public class MovieFormContext :DbContext
    {
        // The DbContext represents the connection to the database. 
        // It tells Entity Framework which tables (DbSets) exist.
        public MovieFormContext(DbContextOptions<MovieFormContext> options) : base(options)
        {
        }
        // Represents the Movies table in the database. 
        // EF Core will map the Movie model to this table.
        public DbSet<Movie>Movies { get; set; }
        // Represents the Categories table in the database. 
        // EF Core will map the Category model to this table.
        public DbSet<Category> Categories { get; set; }

    }
}
