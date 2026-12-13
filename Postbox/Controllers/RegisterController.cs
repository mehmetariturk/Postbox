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
    }
}
