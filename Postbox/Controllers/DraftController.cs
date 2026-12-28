using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Postbox.Context;
using Postbox.Entities;
using Postbox.Models;

namespace Postbox.Controllers
{
    [Authorize]
    public class DraftController : Controller
    {
        private readonly PostboxContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DraftController(PostboxContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var drafts = await _context.Drafts
                .Include(x => x.Category)
                .Where(x => x.AppUserId == user.Id)
                .OrderByDescending(x => x.UpdatedDate)
                .ToListAsync();
                       
            return View(drafts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CreateMessageViewModel createMessageViewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var draft = new Draft
            {
                AppUserId = user.Id,
                ReceiverEmail = createMessageViewModel.ReceiverEmail,
                Subject = createMessageViewModel.Subject,
                MessageDetail = createMessageViewModel.MessageDetail,
                CategoryId = createMessageViewModel.CategoryId == 0 ? null : createMessageViewModel.CategoryId,
                UpdatedDate = DateTime.Now
            };

            _context.Drafts.Add(draft);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Draft saved";

            return RedirectToAction("Index");
        }
    }
}
