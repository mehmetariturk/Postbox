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

            Draft? draft;

            if (createMessageViewModel.DraftId == null)
            {
                draft = new Draft { AppUserId = user.Id };
                _context.Drafts.Add(draft);
            }
            else
            {
                draft = await _context.Drafts
                    .FirstOrDefaultAsync(x => x.DraftId == createMessageViewModel.DraftId && x.AppUserId == user.Id);

                if (draft == null)
                {
                    return NotFound();
                }
            }

            draft.ReceiverEmail = createMessageViewModel.ReceiverEmail;

            draft.Subject = createMessageViewModel.Subject;

            draft.MessageDetail = createMessageViewModel.MessageDetail;

            draft.CategoryId = createMessageViewModel.CategoryId == 0 ? null : createMessageViewModel.CategoryId;

            draft.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Draft saved";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var draft = await _context.Drafts
                .FirstOrDefaultAsync(x => x.DraftId == id && x.AppUserId == user.Id);

            if (draft == null)
            {
                return NotFound();
            }

            _context.Drafts.Remove(draft);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Draft");
        }
    }
}
