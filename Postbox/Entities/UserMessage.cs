namespace Postbox.Entities
{
    public class UserMessage
    {
        public int UserMessageId { get; set; }
        public int MessageId { get; set; }
        public Message Message { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public bool IsSender { get; set; }
        public bool IsRead { get; set; }
        public bool IsStarred { get; set; }
        public bool IsDeleted { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
