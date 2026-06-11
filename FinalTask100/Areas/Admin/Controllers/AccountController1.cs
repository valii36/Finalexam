using FinalTask100.Models;
using FinalTask100.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalTask100.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(UserManager<AppUser> userManager,
                                 SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM modelVM)
        {
            if (!ModelState.IsValid) return View(modelVM);

            var user = await _userManager.FindByNameAsync(modelVM.UserName);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Username və ya şifrə yanlışdır!");
                return View(modelVM);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user, modelVM.Password, modelVM.RememberMe, false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Username və ya şifrə yanlışdır!");
                return View(modelVM);
            }

            return RedirectToAction("Index", "X", new { area = "Admin" });
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account", new { area = "Admin" });
        }
    }


}
