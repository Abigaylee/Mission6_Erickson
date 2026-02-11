
using Microsoft.EntityFrameworkCore;

namespace Mission6_Erickson.Models
{
    public class MovieFormContext :DbContext
    {
        public MovieFormContext(DbContextOptions<MovieFormContext> options) : base(options)
        {
        }
        public DbSet<Movie>Movies { get; set; }
    }
}
