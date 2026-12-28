using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Postbox.Context;
using Postbox.Entities;
using Postbox.Models;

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

        public async Task<IActionResult> Inbox(string? search)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var query = _context.UserMessages
                .Where(x => x.AppUserId == user.Id && !x.IsSender && !x.IsDeleted)
                .Join(_context.Users,
                      userMessage => userMessage.Message.SenderEmail,
                      sender => sender.Email,
                      (userMessage, sender) => new MessageListItemViewModel
                      {
                          MessageId = userMessage.Message.MessageId,
                          SenderName = sender.Name + " " + sender.Surname,
                          Subject = userMessage.Message.Subject,
                          MessageDetail = userMessage.Message.MessageDetail,
                          SendDate = userMessage.Message.SendDate,
                          IsRead = userMessage.IsRead,
                          CategoryName = userMessage.Message.Category.CategoryName
                      });

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Subject.Contains(search)
                                      || x.MessageDetail.Contains(search)
                                      || x.SenderName.Contains(search));
            }

            var messages = await query
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
            
            
            return View(messages);
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var userMessage = await _context.UserMessages
                .Include(x => x.Message)
                .ThenInclude(x => x.Category)
                .FirstOrDefaultAsync(x => x.MessageId == id && x.AppUserId == user.Id);

            if (userMessage == null)
            {
                return NotFound();
            }

            var message = userMessage.Message;

            if (!userMessage.IsRead)
            {
                userMessage.IsRead = true;
                await _context.SaveChangesAsync();
            }

            var sender = await _userManager.FindByEmailAsync(message.SenderEmail);

            var receiver = await _userManager.FindByEmailAsync(message.ReceiverEmail);

            ViewBag.SenderName = sender != null ? (sender.Name + " " + sender.Surname) : message.SenderEmail;

            ViewBag.ReceiverName = receiver != null ? (receiver.Name + " " + receiver.Surname) : message.ReceiverEmail;

            ViewBag.IsReceiver = message.ReceiverEmail == user.Email;

            ViewBag.IsStarred = userMessage.IsStarred;

            ViewBag.IsDeleted = userMessage.IsDeleted;

            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsUnread(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.MessageId == id && x.AppUserId == user.Id && !x.IsSender);

            if (userMessage == null)
            {
                return NotFound();
            }

            if (userMessage.IsRead == true)
            {
                userMessage.IsRead = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Inbox", "Message");
        }

        [HttpGet]
        public async Task<IActionResult> Starred()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var query = _context.UserMessages
                .Where(x => x.AppUserId == user.Id && !x.IsDeleted && x.IsStarred)
                .Join(_context.Users,
                      userMessage => userMessage.Message.SenderEmail,
                      sender => sender.Email,
                      (userMessage, sender) => new MessageListItemViewModel
                      {
                          MessageId = userMessage.MessageId,
                          SenderName = sender.Name + " " + sender.Surname,
                          Subject = userMessage.Message.Subject,
                          MessageDetail = userMessage.Message.MessageDetail,
                          SendDate = userMessage.Message.SendDate,
                          IsRead = userMessage.IsRead,
                          CategoryName = userMessage.Message.Category.CategoryName
                      });
            
            var messages = await query
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStar(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.MessageId == id && x.AppUserId == user.Id);

            if (userMessage == null)
            {
                return NotFound();
            }

            userMessage.IsStarred = !userMessage.IsStarred;

            await _context.SaveChangesAsync();

            return RedirectToAction("MessageDetail", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.MessageId == id && x.AppUserId == user.Id);

            if (userMessage == null)
            {
                return NotFound();
            }

            userMessage.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(userMessage.IsSender ? "Sendbox" : "Inbox");
        }

        [HttpGet]
        public async Task<IActionResult> Trash()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var query = _context.UserMessages
                .Where(x => x.AppUserId == user.Id && x.IsDeleted)
                .Join(_context.Users,
                      userMessage => userMessage.Message.SenderEmail,
                      sender => sender.Email,
                      (userMessage, sender) => new MessageListItemViewModel
                      {
                          MessageId = userMessage.MessageId,
                          SenderName = sender.Name + " " + sender.Surname,
                          Subject = userMessage.Message.Subject,
                          MessageDetail = userMessage.Message.MessageDetail,
                          SendDate = userMessage.Message.SendDate,
                          IsRead = userMessage.IsRead,
                          CategoryName = userMessage.Message.Category.CategoryName
                      });

            var messages = await query
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.MessageId == id && x.AppUserId == user.Id);

            if (userMessage == null)
            {
                return NotFound();
            }

            userMessage.IsDeleted = false;

            await _context.SaveChangesAsync();

            return RedirectToAction("Trash", "Message");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePermanently(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.MessageId == id && x.AppUserId == user.Id && x.IsDeleted);

            if (userMessage == null)
            {
                return NotFound();
            }

            _context.UserMessages.Remove(userMessage);

            await _context.SaveChangesAsync();

            return RedirectToAction("Trash", "Message");
        }

        [HttpGet]
        public async Task<IActionResult> EditDraft(int id)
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

            var model = new CreateMessageViewModel
            {
                DraftId = draft.DraftId,
                CategoryId = draft.CategoryId ?? 0,
                MessageDetail = draft.MessageDetail,
                Subject = draft.Subject,
                ReceiverEmail = draft.ReceiverEmail
            };

            await LoadCategories();

            await LoadContacts();

            return View("CreateMessage", model);
        }

        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var message = await _context.Messages.FirstOrDefaultAsync(x => x.MessageId == id && x.ReceiverEmail == user.Email);

            if (message == null)
            {
                return NotFound();
            }

            var model = new CreateMessageViewModel
            {
                ReceiverEmail = message.SenderEmail,
                Subject = message.Subject.StartsWith("Re: ") ? message.Subject : "Re: " + message.Subject 
            };

            await LoadCategories();

            await LoadContacts();

            return View("CreateMessage", model);
        }

        [HttpGet]
        public async Task<IActionResult> Forward(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var message = await _context.Messages.FirstOrDefaultAsync(x => x.MessageId == id && (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));

            if (message == null)
            {
                return NotFound();
            }

            var model = new CreateMessageViewModel
            {
                Subject = message.Subject.StartsWith("Fwd: ") ? message.Subject : "Fwd: " + message.Subject,
                MessageDetail = message.MessageDetail
            };

            await LoadCategories();

            await LoadContacts();

            return View("CreateMessage", model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateMessage()
        {
            await LoadCategories();

            await LoadContacts();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(CreateMessageViewModel createMessageViewModel)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();

                await LoadContacts();

                return View(createMessageViewModel);
            }

            var receiver = await _userManager.FindByEmailAsync(createMessageViewModel.ReceiverEmail);

            if (receiver == null)
            {
                ModelState.AddModelError("ReceiverEmail", "No user found with the provided email address.");
                await LoadCategories();

                await LoadContacts();

                return View(createMessageViewModel);
            }

            var sender = await _userManager.GetUserAsync(User);

            if (sender == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var message = new Message
            {
                SenderEmail = sender.Email,
                ReceiverEmail = receiver.Email,
                Subject = createMessageViewModel.Subject,
                MessageDetail = createMessageViewModel.MessageDetail,
                CategoryId = createMessageViewModel.CategoryId,
                SendDate = DateTime.Now,
                UserMessages = new List<UserMessage>
                {
                    new UserMessage { AppUserId = sender.Id, IsSender = true, IsRead = true, CategoryId = createMessageViewModel.CategoryId },
                    new UserMessage { AppUserId = receiver.Id, IsSender = false, IsRead = false, CategoryId = createMessageViewModel.CategoryId },
                }
            };

            _context.Messages.Add(message);

            if (createMessageViewModel.DraftId != null)
            {
               var draft = await _context.Drafts
                    .FirstOrDefaultAsync(x => x.DraftId == createMessageViewModel.DraftId && x.AppUserId == sender.Id);

                if (draft != null)
                {
                    _context.Drafts.Remove(draft);
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Message sent";
            return RedirectToAction("Inbox");
        }

        private async Task LoadCategories()
        {
            var categories = await _context.Categories.ToListAsync();

            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.CategoryId.ToString()
            }).ToList();
        }

        private async Task LoadContacts()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return;
            }

            var emails = await _context.Messages
                .Where(x => x.ReceiverEmail == user.Email || x.SenderEmail == user.Email)
                .Select(x => x.SenderEmail == user.Email ? x.ReceiverEmail : x.SenderEmail)
                .Distinct()
                .ToListAsync();

            var contacts = await _context.Users
                .Where(x => emails.Contains(x.Email))
                .ToListAsync();

            ViewBag.Contacts = contacts.Select(x => new SelectListItem
            {
                Text = x.Name + " " + x.Surname,
                Value = x.Email
                
            }).ToList();
        }

        public async Task<IActionResult> Sendbox(string? search)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("SignIn", "Login");
            }

            var query = _context.UserMessages
                .Where(x => x.AppUserId == user.Id && x.IsSender && !x.IsDeleted)
                .Join(_context.Users,
                      userMessage => userMessage.Message.ReceiverEmail,
                      receiver => receiver.Email,
                      (userMessage, receiver) => new MessageListItemViewModel
                      {
                          MessageId = userMessage.MessageId,
                          ReceiverName = receiver.Name + " " + receiver.Surname,
                          Subject = userMessage.Message.Subject,
                          MessageDetail = userMessage.Message.MessageDetail,
                          SendDate = userMessage.Message.SendDate,
                          CategoryName = userMessage.Message.Category.CategoryName
                      });
                
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Subject.Contains(search)
                                      || x.MessageDetail.Contains(search)
                                      || x.ReceiverName.Contains(search));
            }

            var messages = await query
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(messages);
        }
    }
}
