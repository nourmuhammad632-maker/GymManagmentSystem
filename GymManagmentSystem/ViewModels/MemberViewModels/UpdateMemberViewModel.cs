using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.MemberViewModels
{
    public class UpdateMemberViewModel
    {
        
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is Required ")]
        [StringLength(100, ErrorMessage = "Email Is maximum 100 chars")]
        [EmailAddress(ErrorMessage = "Wrong Email Format")]

        public string Email { get; set; }


        [Required(ErrorMessage = "Phone Is Requried")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(012|011|010|015)\d{8}$")]
        public string Phone { get; set; }

        public int BuildingNumber { get; set; }



        [Required(ErrorMessage = "City Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City Must Be IN 2 : 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City is Letters and Space Only")]
        public string City { get; set; }

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Street Must Be IN 2 : 100")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street is Letters and Space Only")]

        public string Street { get; set; }



    }
}
