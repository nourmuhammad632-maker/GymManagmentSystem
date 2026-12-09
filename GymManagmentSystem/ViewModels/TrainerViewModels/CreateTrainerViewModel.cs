using GymManagmentSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.TrainerViewModels
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name Is Required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name Mast be in Range from 2 to 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage ="Name must be chars and white spaces")]

        public string Name { get; set; } = default!;


        [Required(ErrorMessage ="Email is Required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Range of Email is 2 : 50")]
        [EmailAddress(ErrorMessage ="Invalid Format Email")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage ="Phone Number is Required")]
        [RegularExpression(@"^(012|010|011|015)\d{8}$")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;



        [Required(ErrorMessage ="Date of Birth Is Required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }


        [Required(ErrorMessage ="Please enter the Gender")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required]
        [EnumDataType(typeof(Specialites))]
        [Display(Name="Specialty")]
        public Specialites Specialites { get; set; }

        [Required]
        [Range(1, 9000)]
        [Display(Name = "Building No.")]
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
