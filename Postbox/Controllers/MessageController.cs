using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Postbox.Context;
using Postbox.Entities;

namespace Postbox.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly PostboxContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(PostboxContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }
            
            var messages = await _context.Messages.Include(x => x.Category).Where(x => x.ReceiverEmail == user.Email).OrderByDescending(x => x.SendDate).ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login"); 
            }

            var message = await _context.Messages.Include(x => x.Category).FirstOrDefaultAsync(x => x.MessageId == id && x.ReceiverEmail == user.Email);

            if (message == null)
            {
                return NotFound();
            }

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }
    }
}
