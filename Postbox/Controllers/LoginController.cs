using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Postbox.Entities;
using Postbox.Models;

namespace Postbox.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;

        public LoginController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Inbox", "Message");
            }

            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userLoginViewModel);
            }

            AppUser? appUser = await _userManager.FindByNameAsync(userLoginViewModel.Username);

            if (appUser == null)
            {
                ModelState.AddModelError("", "Username or password is incorrect.");
                return View(userLoginViewModel);
            }

            
            var result = await _signInManager.PasswordSignInAsync(appUser, userLoginViewModel.Password, userLoginViewModel.RememberMe, true);

            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Too many failed attempts. Try again later.");
                return View(userLoginViewModel);
            }

            if (result.IsNotAllowed && await _userManager.CheckPasswordAsync(appUser, userLoginViewModel.Password))
            {
                return RedirectToAction("ConfirmMail", "Register", new { email = appUser.Email });
            }

            ModelState.AddModelError("", "Username or password is incorrect.");

            return View(userLoginViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("SignIn", "Login");
        }
    }
}
