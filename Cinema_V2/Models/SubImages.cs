namespace Cinema_V2.Models
{
    public class SubImages
    {
        public int Id { get; set; }
        public string Image { get; set; } = string.Empty;
        public Movie? Movie { get; set; }
    }
}
