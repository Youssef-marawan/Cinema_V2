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
    [Authorize(Roles =$"{SD.ADMIN_ROLE},{SD.SUPER_ADMIN_ROLE}")]
    [Area("Admin")]
    public class ActorController : Controller
    {

        private readonly ApplicationDbContext _DbContext;

        public ActorController(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public IActionResult Index(int currentPage = 1)
        {
            var Actor = _DbContext.Actors.AsNoTracking().AsQueryable();

            var totalMovies = Actor.Count();

            Actor = Actor.Skip((currentPage - 1) * 10).Take(10);

            var ActorVM = new ViewModel.ActorVM()
            {
                Actors = Actor.ToList(),    

                TotalPages = (int)Math.Ceiling((double)totalMovies / 10),

                CurrentPage = currentPage
            };

            return View(ActorVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Actor actor, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null && Image.Length > 0)
                {
                    var FileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\actors", FileName);
                    using (var stream = System.IO.File.Create(pathName))
                    {
                        Image.CopyTo(stream);
                    }
                    actor.Image = FileName;
                    _DbContext.Actors.Add(actor);
                    _DbContext.SaveChanges();
                    
                    return RedirectToAction("Index", "Actor", new { area = "Admin" });
                }
            }  
            return View(actor);
        }
        [Authorize(Roles = SD.SUPER_ADMIN_ROLE)]
        public IActionResult Delete(int id)
        {
            var actor = _DbContext.Actors.Find(id);
            if (actor != null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\actors", actor.Image);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _DbContext.Actors.Remove(actor);
                _DbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var actor = _DbContext.Actors.AsNoTracking()
                .FirstOrDefault(m => m.Id == id);
            return View(actor);
        }
        [HttpPost]
        public IActionResult Edit(Actor actor, IFormFile? Image)
        {
            if (Image is not null && Image.Length > 0)
            {
                var FileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                var pathName = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\actors", FileName);
                var oldActor = _DbContext.Actors.AsNoTracking().FirstOrDefault(m => m.Id == actor.Id);

                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\actors", oldActor.Image);

                using (var stream = System.IO.File.Create(pathName))
                {
                    Image.CopyTo(stream);
                }
                actor.Image = FileName;

                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }
            else
            {
                var existingActor = _DbContext.Actors.AsNoTracking().FirstOrDefault(m => m.Id == actor.Id);
                if (existingActor != null)
                {
                    actor.Image = existingActor.Image;
                }
            }
            _DbContext.Actors.Update(actor);
            _DbContext.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
