
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_Erickson.Models
{
    public class Movie
    {
        // Primary key for the Movie table
        [Key]

        public int MovieId { get; set; }

        // Title of the movie (required by your form)
        public string Title { get; set; }

        // Foreign key linking this movie to a Category
        public int CategoryId { get; set; }

        // Release year of the movie
        public int Year { get; set; }

        // Director name (optional)
        public string? Director { get; set; }

        // Movie rating (G, PG, PG-13, R)
        public string? Rating { get; set; }

        // Whether the movie is edited (stored as int: 0/1)
        public int Edited { get; set; }

        // Whether the movie has been copied to Plex (stored as int: 0/1)
        public int CopiedToPlex { get; set; }

        // Who the movie was lent to (optional)
        public string? LentTo { get; set; }

        // Notes about the movie (optional, limited in form)
        public string? Notes { get; set; }

        // Navigation property — allows EF Core to load the related Category object 
        // [ForeignKey] tells EF that CategoryId is the FK for this relationship
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

    }
}
