using System.ComponentModel.DataAnnotations;

namespace Postbox.Models
{
    public class CreateMessageViewModel
    {
        [Required(ErrorMessage = "Recipient is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string ReceiverEmail { get; set; }

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(100, ErrorMessage = "Subject cannot exceed 100 characters.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
        public string MessageDetail { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }
        public int? DraftId { get; set; }
    }
}
