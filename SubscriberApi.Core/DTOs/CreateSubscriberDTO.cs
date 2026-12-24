using System.ComponentModel.DataAnnotations;

namespace SubscriberApi.Core.DTOs
{
    public class CreateSubscriberDTO
    {
        [Required(ErrorMessage = "Name is a required field")]
        [StringLength(100, MinimumLength = 1)]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Phone Number is a required field")]
        [RegularExpression(@"^\d{3}-\d{3}$", ErrorMessage = "Valid number format: XXX-XXX")]
        public required string PhoneNumber { get; set; }
    }
}
