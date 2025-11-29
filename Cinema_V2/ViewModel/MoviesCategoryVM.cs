namespace Cinema_V2.ViewModel
{
    public class MoviesCategoryVM
    {
        public IEnumerable<Cinema_V2.Models.Movie>? Movies { get; set; }
        public IEnumerable<Cinema_V2.Models.Category>? Categories { get; set; }
        public int CategorySelected { get; set; } = 0;
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
