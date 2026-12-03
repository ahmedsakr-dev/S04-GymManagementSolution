using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 365, ErrorMessage = "Duration days must be between 1 and 365 days")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Display(Name = "Price (EGP)")]
        [Range(0.01, 1000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
    }
}
