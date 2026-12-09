using GymManagmentSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.TrainerViewModels
{
    public class UpdateTrainerViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage ="Email Is required")]
        [StringLength(100)]
        [EmailAddress]
        public string Email {  get; set; }



        [Required(ErrorMessage = "Phone Is Requried")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(012|011|010|015)\d{8}$")]
        public string Phone { get; set; }
        [Required]
        [EnumDataType(typeof(Specialites))]
        public Specialites Specialites { get; set; }

        [Required]
        [Range(1, 9000)]
        public int BuildingNumber { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string City { get; set; } = default!;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string Street { get; set; } = default!;
    }
}
