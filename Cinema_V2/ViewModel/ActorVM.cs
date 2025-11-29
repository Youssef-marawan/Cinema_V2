namespace Cinema_V2.ViewModel
{
    internal class ActorVM
    {
     
        public IEnumerable<Cinema_V2.Models.Actor>? Actors { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}