using Cinema_V2.DataAccess;
using Cinema_V2.Models;
using Cinema_V2.Utilities;
using Cinema_V2.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;

namespace Cinema_V2.Areas.Admin.Controllers
{
    [Authorize(Roles = $"{SD.ADMIN_ROLE},{SD.SUPER_ADMIN_ROLE}")]
    [Area("Admin")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public MovieController(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public IActionResult Index(int currentPage = 1)
        {
            var movies = _DbContext.Movies.Include(e => e.Category).AsNoTracking().AsQueryable();
            var Categories = _DbContext.Categories.AsNoTracking().AsQueryable();

            var totalMovies = movies.Count();

            movies = movies.Skip((currentPage - 1) * 10).Take(10);

            var moviesCategoryVM = new ViewModel.MoviesCategoryVM()
            {
                Movies = movies.ToList(),

                Categories = Categories.ToList(),

                TotalPages = (int)Math.Ceiling((double)totalMovies / 10),

                CurrentPage = currentPage
            };

            return View(moviesCategoryVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var categories = _DbContext.Categories.ToList();
            var actors = _DbContext.Actors.ToList();
            var companies = _DbContext.ProductionCompanies.ToList();

            ViewBag.Categories = categories;
            ViewBag.Actors = actors;
            ViewBag.Companies = companies;

            return View();
        }
        [HttpPost]
        public IActionResult Create(Movie movie, IFormFile MainImage)
        {
            if (ModelState.IsValid)
            {
                if (MainImage is not null && MainImage.Length > 0)
                {
                    var FileName = Guid.NewGuid().ToString() + Path.GetExtension(MainImage.FileName);
                    var pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movies", FileName);
                    using (var stream = System.IO.File.Create(pathName))
                    {
                        MainImage.CopyTo(stream);
                    }
                    movie.MainImage = FileName;
                    _DbContext.Movies.Add(movie);
                    _DbContext.SaveChanges();
                    /* if (movie.Actors != null && movie.Actors.Any())
                     {
                         var movieActors = movie.Actors.Select(actor => new ActorMovie
                         {
                             MovieId = movie.Id,
                             ActorId = actor
                         }).ToList();

                         _DbContext.ActorMovies.AddRange(movieActors);
                         _DbContext.SaveChanges();
                     }
                    */
                    return RedirectToAction("Index", "Movie", new { area = "Admin" });
                }
            }
            ViewBag.Categories = _DbContext.Categories.ToList();
            ViewBag.Actors = _DbContext.Actors.ToList();
            ViewBag.Companies = _DbContext.ProductionCompanies.ToList();
            return View(movie);
        }
        [Authorize(Roles = SD.SUPER_ADMIN_ROLE)]
        public IActionResult Delete(int id)
        {
            var movie = _DbContext.Movies.Find(id);
            if (movie != null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movies", movie.MainImage);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _DbContext.Movies.Remove(movie);
                _DbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _DbContext.Movies
                .FirstOrDefault(m => m.Id == id);

            ViewBag.Categories = _DbContext.Categories.ToList();
            ViewBag.Actors = _DbContext.Actors.ToList();
            ViewBag.Companies = _DbContext.ProductionCompanies.ToList();

            return View(movie);
        }
        [HttpPost]
        public IActionResult Edit(Movie movie, IFormFile? MainImage)
        {
            if (MainImage is not null && MainImage.Length > 0)
            {
                var FileName = Guid.NewGuid().ToString() + Path.GetExtension(MainImage.FileName);
                var pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movies", FileName);
                var oldMovie = _DbContext.Movies.AsNoTracking().FirstOrDefault(m => m.Id == movie.Id);
                
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movies", oldMovie.MainImage);
                
                using (var stream = System.IO.File.Create(pathName))
                {
                    MainImage.CopyTo(stream);
                }
                movie.MainImage = FileName;

                if (System.IO.File.Exists(oldPath))
                {
                     System.IO.File.Delete(oldPath);
                }
            }
            else
            {
                var existingMovie = _DbContext.Movies.AsNoTracking().FirstOrDefault(m => m.Id == movie.Id);
                if (existingMovie != null)
                {
                    movie.MainImage = existingMovie.MainImage;
                }
            }
            _DbContext.Movies.Update(movie);
            _DbContext.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
