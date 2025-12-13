using Cinema_V2.DataAccess;
using Cinema_V2.Models;
using Cinema_V2.Utilities;
using Cinema_V2.ViewModel;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;
using System.Threading.Tasks;


namespace Cinema_V2.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _SignInManager;
        private readonly IEmailSender _emailSender;
        private readonly ApplicationDbContext _DbContext;


        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignIn, IEmailSender emailSender, ApplicationDbContext context)
        {
            _userManager = userManager;
            _SignInManager = SignIn;
            _emailSender = emailSender;
            _DbContext = context;
        }

        public async Task<IActionResult> Logout()
        {
            await _SignInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {

            if (!ModelState.IsValid)
                return View(registerVM);


            var user = new ApplicationUser
            {
                Name = registerVM.Name,
                Address = registerVM.Address,
                Email = registerVM.Email,
                UserName = registerVM.UserName,
            };

            var result = await _userManager.CreateAsync(user, registerVM.Password);

            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                    ModelState.AddModelError(string.Empty, item.Code);

                return View(registerVM);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = Url.Action("Confirm", "Account", new { area = "Identity", token, user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(
            user.Email,
            "Cinema_v2 - Please Confirm Your Email",
            $@"
                <h2>Welcome to Cinema_v2 🎬</h2>
                <p>Please confirm your email by clicking the button below:</p>
                <a href='{link}' 
                   style='display:inline-block;padding:10px 20px;background:#4CAF50;color:white;
                   text-decoration:none;border-radius:5px;font-weight:bold;'>
                   Confirm Email
                </a>
                <p>If the button doesn’t work, use this link:</p>
                <p>{link}</p>
               "
             );

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Confirm(string token, string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
                return NotFound();

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);

                return View("Login");
            }
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid)
                return View(loginVM);
            var user = await _userManager.FindByEmailAsync(loginVM.UserNameOrEmail) ??
                  await _userManager.FindByNameAsync(loginVM.UserNameOrEmail);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt");
                return View(loginVM);
            }
            var result = await _SignInManager.PasswordSignInAsync(user, loginVM.Password, loginVM.RememberMe, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                if (!user.LockoutEnabled)
                {
                    ModelState.AddModelError(string.Empty, "Blocked User");
                    return View(loginVM);

                }
                if (result.IsNotAllowed)
                    ModelState.AddModelError(string.Empty, "Please Confirm Your Account!");
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid User Name / Email Or Password");
                }
                return View(loginVM);
            }
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        [HttpGet]
        public IActionResult ResendEmailConfirmation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationVM resendEmailConfirmationVM)
        {
            if (!ModelState.IsValid)
                return View(resendEmailConfirmationVM);

            var user = await _userManager.FindByNameAsync(resendEmailConfirmationVM.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(resendEmailConfirmationVM.UserNameOrEmail);

            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid User Name / Email");
                return View(resendEmailConfirmationVM);
            }

            if (!user.EmailConfirmed)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var link = Url.Action("Confirm", "Account", new { area = "Identity", token, user.Id }, Request.Scheme);
                await _emailSender.SendEmailAsync(user.Email!, "Cinema_v2 - Please Confirm Your Email",
                   $@"
                    <h2>Welcome to Cinema_v2 🎬</h2>
                    <p>Please confirm your email by clicking the button below:</p>
                    <a href='{link}' 
                       style='display:inline-block;padding:10px 20px;background:#4CAF50;color:white;
                       text-decoration:none;border-radius:5px;font-weight:bold;'>
                       Confirm Email
                    </a>
                    <p>If the button doesn’t work, use this link:</p>
                    <p>{link}</p>
                    ");
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordVM forgetPasswordVM)
        {
            if (!ModelState.IsValid)
                return View(forgetPasswordVM);

            var user = await _userManager.FindByNameAsync(forgetPasswordVM.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(forgetPasswordVM.UserNameOrEmail);

            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid User Name / Email");
                return View(forgetPasswordVM);
            }

            var otp = new Random().Next(1000, 9999);

            await _emailSender.SendEmailAsync(user.Email!, "Cinema_V2 - Reset Password",
                    $"<h1>Please Reset your account using otp: {otp}. Please Keep it in secret.");


            await _DbContext.ApplicationUserOTPs.AddAsync(new()
            {
                OTP = otp.ToString(),
                ApplicationUserId = user.Id,
            });
            await _DbContext.SaveChangesAsync();

            return RedirectToAction("ValidateOTP", new { userId = user.Id });
        }

        [HttpGet]
        public IActionResult ValidateOTP(string userId)
        {
            if (userId is null)
                return NotFound();

            return View(new ValidateOTPVM()
            {
                UserId = userId
            });
        }

        [HttpPost]
        public async Task<IActionResult> ValidateOTP(ValidateOTPVM validateOTPVM)
        {
            if (!ModelState.IsValid)
                return View(validateOTPVM);

            var user = await _userManager.FindByIdAsync(validateOTPVM.UserId);

            if (user is null)
                return NotFound();

            var result = await _DbContext.ApplicationUserOTPs.FirstOrDefaultAsync(e => e.ApplicationUserId == user.Id && e.OTP == validateOTPVM.OTP && e.IsValid && e.ValidTo > DateTime.UtcNow);

            if (result is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid or Expired OTP");

                return View(validateOTPVM);
            }

            result.IsValid = false;
            await _DbContext.SaveChangesAsync();

            return RedirectToAction("ResetPassword", new { userId = user.Id });
        }

        [HttpGet]
        public IActionResult ResetPassword(string userId)
        {
            if (userId is null)
                return NotFound();

            return View(new ResetPasswordVM()
            {
                UserId = userId
            });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM resetPasswordVM)
        {
            if (!ModelState.IsValid)
                return View(resetPasswordVM);

            var user = await _userManager.FindByIdAsync(resetPasswordVM.UserId);

            if (user is null)
                return NotFound();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, resetPasswordVM.Password);

            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                    ModelState.AddModelError(string.Empty, item.Code);

                return View(resetPasswordVM);
            }

            return RedirectToAction("Login");
        }
    }

}
