using Postbox.Context;
using Postbox.Models;
using Postbox.Services.Abstract;
using Microsoft.EntityFrameworkCore;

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
            var query = _context.UserMessages
                .Where(x => x.AppUserId == userId && !x.IsSender && !x.IsDeleted)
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

            return messages;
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

            return messages;
        }

        public async Task<List<MessageListItemViewModel>> GetStarredAsync(string userId)
        {
            var query = _context.UserMessages
                .Where(x => x.AppUserId == userId && !x.IsDeleted && x.IsStarred)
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

            return messages;
        }

        public async Task<List<MessageListItemViewModel>> GetTrashAsync(string userId)
        {
            var query = _context.UserMessages
                .Where(x => x.AppUserId == userId && x.IsDeleted)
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

            return messages;
        }
    }
}
