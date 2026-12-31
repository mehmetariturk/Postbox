using Microsoft.EntityFrameworkCore;
using Postbox.Context;
using Postbox.Entities;
using Postbox.Models;
using Postbox.Services.Abstract;

namespace Postbox.Services.Concrete
{
    public class MessageService : IMessageService
    {
        private readonly PostboxContext _context;

        public MessageService(PostboxContext context)
        {
            _context = context;
        }

        public async Task<List<MessageListItemViewModel>> GetInboxAsync(string userId, string? search)
        {
            var userMessages = _context.UserMessages
                .Where(x => x.AppUserId == userId && !x.IsSender && !x.IsDeleted);

            var query = ToListItems(userMessages);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Subject.Contains(search)
                                      || x.MessageDetail.Contains(search)
                                      || x.SenderName.Contains(search));
            }

            return await query
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
        }

        public async Task<List<MessageListItemViewModel>> GetSentAsync(string userId, string? search)
        {
            var query = _context.UserMessages
                .Where(x => x.AppUserId == userId && x.IsSender && !x.IsDeleted)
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
                          CategoryName = userMessage.Category.CategoryName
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

            return messages;
        }

        public async Task<List<MessageListItemViewModel>> GetStarredAsync(string userId)
        {
            var userMessages = _context.UserMessages
                .Where(x => x.AppUserId == userId && !x.IsDeleted && x.IsStarred);

            return await ToListItems(userMessages)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
        }

        public async Task<List<MessageListItemViewModel>> GetTrashAsync(string userId)
        {
            var userMessages = _context.UserMessages
                .Where(x => x.AppUserId == userId && x.IsDeleted);

            return await ToListItems(userMessages)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
        }

        public async Task<bool> ChangeCategoryAsync(string userId, int messageId, int categoryId)
        {
            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.AppUserId == userId && x.MessageId == messageId);

            if (userMessage == null)
            {
                return false;
            }

            userMessage.CategoryId = categoryId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<MessageListItemViewModel>> GetByCategoryAsync(string userId, int categoryId)
        {
            var categoryMessages = _context.UserMessages
                .Where(x => x.AppUserId == userId && !x.IsDeleted && x.CategoryId == categoryId);

            return await ToListItems(categoryMessages)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
        }

        public async Task<bool> ToggleStarAsync(string userId, int messageId)
        {
            var userMessage = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.MessageId == messageId && x.AppUserId == userId);

            if (userMessage == null)
            {
                return false;
            }

            userMessage.IsStarred = !userMessage.IsStarred;

            await _context.SaveChangesAsync();

            return true;
        }

        private IQueryable<MessageListItemViewModel> ToListItems(IQueryable<UserMessage> userMessages)
        {
            return userMessages.Join(_context.Users,
                userMessage => userMessage.IsSender ? userMessage.Message.ReceiverEmail : userMessage.Message.SenderEmail,
                sender => sender.Email,
                (userMessage, sender) => new MessageListItemViewModel
                {
                    MessageId = userMessage.MessageId,
                    SenderName = sender.Name + " " + sender.Surname,
                    Subject = userMessage.Message.Subject,
                    MessageDetail = userMessage.Message.MessageDetail,
                    SendDate = userMessage.Message.SendDate,
                    IsRead = userMessage.IsRead,
                    IsSender = userMessage.IsSender,
                    CategoryName = userMessage.Category.CategoryName
                });
        }
    }
}
