using Postbox.Models;

namespace Postbox.Services.Abstract
{
    public interface IMessageService
    {
        Task<List<MessageListItemViewModel>> GetInboxAsync(string userId, string? search);
    }
}
