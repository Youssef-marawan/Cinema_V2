using Cinema_V2.DataAccess;
using Cinema_V2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema_V2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _SignInManager;
        private readonly ApplicationDbContext _DbContext;


        public UserController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignIn, ApplicationDbContext context)
        {
            _userManager = userManager;
            _SignInManager = SignIn;
            
            _DbContext = context;
        }
        public IActionResult Index()
        {
            var users = _userManager.Users.AsNoTracking().AsQueryable();

            return View(users.AsEnumerable());
        }

        public async Task<IActionResult> LockUnLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
                return NotFound();

            user.LockoutEnabled = !user.LockoutEnabled;
            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }

    }
}
