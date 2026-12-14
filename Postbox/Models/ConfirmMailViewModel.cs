using System.ComponentModel.DataAnnotations;

namespace Postbox.Models
{
    public class ConfirmMailViewModel
    {
        public string Email { get; set; }

        [Required(ErrorMessage = "Code is required.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Code must be 6 digits.")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Code must contain only digits.")]
        public string Code { get; set; }
    }
}
