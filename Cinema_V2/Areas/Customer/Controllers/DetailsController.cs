using Cinema_V2.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_V2.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class DetailsController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public DetailsController(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public IActionResult Index(int id)
        {
            var movie = _DbContext.Movies.Find(id);
            if (movie == null)
                return RedirectToAction("Index", "Home", new { area = "Customer" });
            else
                return View(movie);
           
        }
    }
}
