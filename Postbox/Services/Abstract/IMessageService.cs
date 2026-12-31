using Postbox.Models;

namespace Postbox.Services.Abstract
{
    public interface IMessageService
    {
        Task<List<MessageListItemViewModel>> GetInboxAsync(string userId, string? search);
        Task<List<MessageListItemViewModel>> GetSentAsync(string userId, string? search);
        Task<List<MessageListItemViewModel>> GetStarredAsync(string userId);
        Task<List<MessageListItemViewModel>> GetTrashAsync(string userId);
        Task<bool> ChangeCategoryAsync(string userId, int messageId, int categoryId);
        Task<List<MessageListItemViewModel>> GetByCategoryAsync(string userId, int categoryId);
        Task<bool> ToggleStarAsync(string userId, int messageId);
    }
}
