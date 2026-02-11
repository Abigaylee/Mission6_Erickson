using System.ComponentModel.DataAnnotations;

namespace Mission6_Erickson.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Category { get; set; }
        public int Year { get; set; }
        public required string Director { get; set; }
        public required string Rating { get; set; }
        public bool? Edited { get; set; }
        public string? LentTo { get; set; }
        public string? Notes { get; set; }
    }
}
