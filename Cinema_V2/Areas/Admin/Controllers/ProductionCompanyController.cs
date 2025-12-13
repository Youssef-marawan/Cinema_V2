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
    public class ProductionCompanyController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public ProductionCompanyController(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public IActionResult Index(int currentPage = 1)
        {
            var Company = _DbContext.ProductionCompanies.AsNoTracking().AsQueryable();

            var totalMovies = Company.Count();

            Company = Company.Skip((currentPage - 1) * 10).Take(10);

            var companyVM = new ViewModel.CompanyVM()
            { 
                companies = Company.ToList(),

                TotalPages = (int)Math.Ceiling((double)totalMovies / 10),

                CurrentPage = currentPage
            };

            return View(companyVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(ProductionCompany company, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null && Image.Length > 0)
                {
                    var FileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\ProductionCompany", FileName);
                    using (var stream = System.IO.File.Create(pathName))
                    {
                        Image.CopyTo(stream);
                    }
                    company.Image = FileName;
                    _DbContext.ProductionCompanies.Add(company);
                    _DbContext.SaveChanges();

                    return RedirectToAction("Index", "ProductionCompany", new { area = "Admin" });
                }
            }
            return View(company);
        }
        [Authorize(Roles = SD.SUPER_ADMIN_ROLE)]
        public IActionResult Delete(int id)
        {
            var company = _DbContext.ProductionCompanies.Find(id);
            if (company != null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\ProductionCompany", company.Image);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _DbContext.ProductionCompanies.Remove(company);
                _DbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var company = _DbContext.ProductionCompanies.AsNoTracking()
                .FirstOrDefault(m => m.Id == id);
            return View(company);
        }
        [HttpPost]
        public IActionResult Edit(ProductionCompany company, IFormFile? Image)
        {
            if (Image is not null && Image.Length > 0)
            {
                var FileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                var pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\ProductionCompany", FileName);
                var oldCompany = _DbContext.ProductionCompanies.AsNoTracking().FirstOrDefault(m => m.Id == company.Id);

                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\ProductionCompany", oldCompany.Image);

                using (var stream = System.IO.File.Create(pathName))
                {
                    Image.CopyTo(stream);
                }
                company.Image = FileName;

                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }
            else
            {
                var existingActor = _DbContext.ProductionCompanies.AsNoTracking().FirstOrDefault(m => m.Id == company.Id);
                if (existingActor != null)
                {
                    company.Image = existingActor.Image;
                }
            }
            _DbContext.ProductionCompanies.Update(company);
            _DbContext.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
