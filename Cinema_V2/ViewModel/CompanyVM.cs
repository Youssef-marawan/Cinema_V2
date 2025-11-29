namespace Cinema_V2.ViewModel
{
    internal class CompanyVM
    {
        public CompanyVM()
        {
        }
        public IEnumerable<Cinema_V2.Models.ProductionCompany>? companies { get; set; }

        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}