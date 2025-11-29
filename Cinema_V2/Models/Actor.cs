using System.ComponentModel.DataAnnotations;

namespace Cinema_V2.Models
{
    public class Actor
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public List<ActorMovie>? ListMovies { get; set; }
        
    }
}
