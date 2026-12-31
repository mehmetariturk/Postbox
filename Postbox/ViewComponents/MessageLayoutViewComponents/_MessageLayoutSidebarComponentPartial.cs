using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Postbox.Context;
using Postbox.Entities;

namespace Postbox.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly PostboxContext _context;
        private readonly UserManager<AppUser> _userManager;

        public _MessageLayoutSidebarComponentPartial(PostboxContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.Labels = await _context.Categories
                .ToListAsync();

            var user = await _userManager.GetUserAsync(UserClaimsPrincipal);

            if (user == null)
            {
                return View(0);
            }

            int unreadCount = await _context.UserMessages
                .Where(x => x.AppUserId == user.Id && !x.IsSender && !x.IsDeleted && !x.IsRead)
                .CountAsync();

            ViewBag.StarredCount = await _context.UserMessages
                .Where(x => x.AppUserId == user.Id && !x.IsDeleted && x.IsStarred)
                .CountAsync();

            return View(unreadCount);
        }
    }
}
