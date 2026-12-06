using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.NewFolder
{
    public class UpdatePlanViewModel
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage ="Description is required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description must be betwenn 5 :200 ")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage ="Price is required")]
        [Range(0.1,10000,ErrorMessage ="Price Must Be between 0.1 : 10000")]
        [Display(Name ="Price [EGP]")]
        public decimal Price { get; set; }
        [Required(ErrorMessage ="Duration Days is require")]
        [Range(0.1, 10000,ErrorMessage = "Price must be between 0.1 and 10000")]
        public int  DurationDays { get; set; } 

    }
}
