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
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public CategoryController(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public IActionResult Index(int currentPage = 1)
        {
            var category = _DbContext.Categories.AsNoTracking().AsQueryable();

            var totalMovies = category.Count();

            category = category.Skip((currentPage - 1) * 10).Take(10);

            var categoryVM = new ViewModel.CategoryVM()
            {
                categories = category.ToList(),

                TotalPages = (int)Math.Ceiling((double)totalMovies / 10),

                CurrentPage = currentPage
            };

            return View(categoryVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
               
                    _DbContext.Categories.Add(category);
                    _DbContext.SaveChanges();
                return RedirectToAction("Index", "Category", new { area = "Admin" });
                
            }
            return View(category);
        }
        [Authorize(Roles = SD.SUPER_ADMIN_ROLE)]
        public IActionResult Delete(int id)
        {
            var category = _DbContext.Categories.Find(id);
            if (category != null)
            {
                _DbContext.Categories.Remove(category);
                _DbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _DbContext.Categories.AsNoTracking()
                .FirstOrDefault(m => m.Id == id);
            return View(category);
        }
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if(ModelState.IsValid)
            {
                _DbContext.Categories.Update(category);
                _DbContext.SaveChanges();

                return RedirectToAction("Index");
               
            }
            return View(category);


        }
    }
}
