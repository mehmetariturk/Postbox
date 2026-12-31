namespace Postbox.Models
{
    public class MessageListItemViewModel
    {
        public int MessageId { get; set; }
        public string ReceiverName { get; set; }
        public string SenderName { get; set; }
        public string Subject { get; set; }
        public DateTime SendDate { get; set; }
        public string MessageDetail { get; set; }
        public bool IsRead { get; set; }
        public string CategoryName { get; set; }
        public bool IsSender { get; set; }
    }
}
