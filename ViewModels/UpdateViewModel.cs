using System.ComponentModel.DataAnnotations;

namespace Gym_Management_System.ViewModels
{
    public class UpdateViewModel
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;
        
        [Required(ErrorMessage = "Description is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage = "Description must be between 5 & 200 chars")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "DurationDays is Required")]
        [Range(1,365,ErrorMessage = "Duration must be between 1 & 365 days")]
        [Display(Name = "Duration(Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is Required")]
        [Range(0.01, 10000, ErrorMessage = "[Price must be between greater than zero")]
        [Display(Name = "Price(EGP)")]
        public decimal Price { get; set; }
    }
}
