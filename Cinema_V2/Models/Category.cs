using System.ComponentModel.DataAnnotations;

namespace Cinema_V2.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
