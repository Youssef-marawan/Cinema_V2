using Cinema_V2.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema_V2.Areas.Customer.Controllers
{
    [Authorize]
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public HomeController(ApplicationDbContext context)
        {
            _DbContext = context;
        }

        public IActionResult Index(int categorySelected = 0, int currentPage = 1)
        {
            var movies = _DbContext.Movies.Include(e => e.Category).AsNoTracking().AsQueryable();
            var Categories = _DbContext.Categories.AsNoTracking().AsQueryable();
            
            if (categorySelected != 0)
            {
                movies = movies.Where(m => m.Category.Id == categorySelected);
            }
            var totalMovies = movies.Count();

            movies = movies.Skip((currentPage - 1) * 1).Take(1);



            var moviesCategoryVM = new ViewModel.MoviesCategoryVM()
            {
                Movies = movies.ToList(),

                Categories = Categories.ToList(),

                CategorySelected = categorySelected,

                TotalPages = totalMovies / 1,

                CurrentPage = currentPage
            };

            return View(moviesCategoryVM);
        }
    }
}
