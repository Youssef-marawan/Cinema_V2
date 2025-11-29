using System.ComponentModel.DataAnnotations;

namespace Cinema_V2.Models
{
    public class Movie
    {

        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }

        public int DurationMinutes { get; set; }

        public string Director { get; set; } = string.Empty;

        public double Rating { get; set; }

        public string MainImage { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal DiscountPrice { get; set; }

        public bool Status { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public List<SubImages>? SubImages { get; set; }
        public int ProductionCompanyId { get; set; } 

        public ProductionCompany? ProductionCompany { get; set; }

        public List<ActorMovie>? MovieActors { get; set; }



    }
}
