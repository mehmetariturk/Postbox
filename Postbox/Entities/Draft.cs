namespace Postbox.Entities
{
    public class Draft
    {
        public int DraftId { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string? ReceiverEmail { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? Subject { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public string? MessageDetail { get; set; }
    }
}
