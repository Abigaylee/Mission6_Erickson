using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_Erickson.Models
{
    public class Category
    {
        // Primary key for the Category table
        public int CategoryId { get; set; }

        // Name of the category (e.g., Action, Comedy, Drama)
        public string CategoryName { get; set; }

        // Navigation property: a category can have many movies 
        // EF Core uses this to build the one‑to‑many relationship
        public ICollection<Movie> Movies { get; set; }
    }
}

