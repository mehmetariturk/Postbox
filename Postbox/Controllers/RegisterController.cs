using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Postbox.Entities;
using Postbox.Models;
using Postbox.Services.Abstract;
using System.Security.Cryptography;

namespace Postbox.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;

        public RegisterController(UserManager<AppUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userRegisterViewModel);
            }

            int validationCode = RandomNumberGenerator.GetInt32(100000, 1000000);

            AppUser appuser = new AppUser()
            {
                Name = userRegisterViewModel.Name,
                Surname = userRegisterViewModel.Surname,
                Email = userRegisterViewModel.Email,
                UserName = userRegisterViewModel.Username,
                ValidCode = validationCode,
                ValidCodeExpireDate = DateTime.Now.AddMinutes(5)
            };

            var result = await _userManager.CreateAsync(appuser, userRegisterViewModel.Password);

            if (result.Succeeded)
            {
                await _emailService.SendValidationCodeAsync(appuser);
                return RedirectToAction("ConfirmMail", new { email = appuser.Email });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(userRegisterViewModel);
        }

        [HttpGet]
        public IActionResult ConfirmMail(string email)
        {
            ConfirmMailViewModel confirmMailViewModel = new ConfirmMailViewModel()
            {
                Email = email
            };
            return View(confirmMailViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ConfirmMail(ConfirmMailViewModel confirmMailViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(confirmMailViewModel);
            }

            AppUser? appUser = await _userManager.FindByEmailAsync(confirmMailViewModel.Email);

            if (appUser == null || appUser.ValidCode.ToString() != confirmMailViewModel.Code)
            {
                ModelState.AddModelError("", "The code is incorrect or the email is invalid.");
                return View(confirmMailViewModel);
            }

            if (appUser.ValidCodeExpireDate < DateTime.Now)
            {
                ModelState.AddModelError("", "The code has expired. Request a new one.");
                return View(confirmMailViewModel);
            }

            appUser.EmailConfirmed = true;
            appUser.ValidCode = null;
            appUser.ValidCodeExpireDate = null;

            await _userManager.UpdateAsync(appUser);
            return RedirectToAction("SignIn", "Login");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ResendCode(string email)
        {
            AppUser? appUser = await _userManager.FindByEmailAsync(email);

            if (appUser == null)
            {
                return RedirectToAction("SignUp");
            }

            if (appUser.EmailConfirmed)
            {
                return RedirectToAction("SignIn", "Login");
            }

            appUser.ValidCode = RandomNumberGenerator.GetInt32(100000, 1000000);
            appUser.ValidCodeExpireDate = DateTime.Now.AddMinutes(5);
            await _userManager.UpdateAsync(appUser);

            await _emailService.SendValidationCodeAsync(appUser);

            TempData["CodeSent"] = "A new code has been sent to your email.";
            return RedirectToAction("ConfirmMail", new { email = appUser.Email });
        }
    }
}
