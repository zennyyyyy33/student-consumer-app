using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ASPNETCore_DB.Models
{
    public class Consumer
    {
        [Key]
        [Display(Name = "Consumer ID")]
        public int ConsumerId { get; set; }

        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The Full Name may not be shorter than 2 characters or more than 50 characters")]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Only letters and spaces are allowed")]
        public string? FullName { get; set; }

        [Display(Name = "Contact Number")]
        [Required(ErrorMessage = "Contact Number is required")]
        [StringLength(15, ErrorMessage = "Phone number should not exceed 15 characters")]
        [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "Only digits and optional '+' sign are allowed")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [Display(Name = "Shipping Address")]
        [Required(ErrorMessage = "Address is required")]
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string? Address { get; set; }

        [Display(Name = "Profile Image")]
        public string? ImagePath { get; set; }
    }
}
