using Cinema_V2.DataAccess;
using Cinema_V2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cinema_V2.Utilities.DBInitializer
{

    public class DBInitializer : IDBInitializer
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DBInitializer(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
        }

        public void Initialize()
        {
            if (_context.Database.GetPendingMigrations().Any())
            {
                _context.Database.Migrate();
            }

            if (!_roleManager.Roles.Any())
            {
                _roleManager.CreateAsync(new(SD.SUPER_ADMIN_ROLE)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new(SD.ADMIN_ROLE)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new(SD.EMPLOYEE_ROLE)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new(SD.CUSTOMER_ROLE)).GetAwaiter().GetResult();

                _userManager.CreateAsync(new()
                {
                    Email = "SuperAdmin@test.com",
                    EmailConfirmed = true,
                    UserName = "SuperAdmin",
                    Name = "SuperAdmin"
                }, "1234Admin#").GetAwaiter().GetResult();

                _userManager.CreateAsync(new()
                {
                    Email = "Admin@test.com",
                    EmailConfirmed = true,
                    UserName = "Admin",
                    Name = "Admin"
                }, "1234Admin#").GetAwaiter().GetResult();

                

                var userSuper = _userManager.FindByNameAsync("SuperAdmin").GetAwaiter().GetResult();

                _userManager.AddToRoleAsync(userSuper!, SD.SUPER_ADMIN_ROLE).GetAwaiter().GetResult();

                var userAdmin = _userManager.FindByNameAsync("Admin").GetAwaiter().GetResult();

                _userManager.AddToRoleAsync(userAdmin!, SD.ADMIN_ROLE).GetAwaiter().GetResult();
            }
        }
    }
}


