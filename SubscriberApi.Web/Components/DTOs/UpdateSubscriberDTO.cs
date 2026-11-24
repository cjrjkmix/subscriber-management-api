using System.ComponentModel.DataAnnotations;

namespace SubscriberApi.Web.Components.DTOs
{
    public class UpdateSubscriberDTO
    {
        [Required(ErrorMessage = "Name is a requiered field")]
        [StringLength(100, MinimumLength = 1)]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Phone Number is a requierad field")]
        [RegularExpression(@"^\d{3}-\d{3}$", ErrorMessage = "Valid number format: XXX-XXX")]
        public required string PhoneNumber { get; set; }
    }
}
