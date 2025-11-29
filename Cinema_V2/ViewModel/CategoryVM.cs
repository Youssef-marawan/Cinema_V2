namespace Cinema_V2.ViewModel
{
    internal class CategoryVM
    {
        public CategoryVM()
        {
        }
        public IEnumerable<Cinema_V2.Models.Category>? categories { get; set; }

        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}