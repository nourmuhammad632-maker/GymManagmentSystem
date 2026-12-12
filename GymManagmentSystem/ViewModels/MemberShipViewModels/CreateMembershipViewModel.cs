using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.MemberShipViewModels
{
    public class CreateMembershipViewModel
    {

        [Range(1,9000,ErrorMessage ="Plan Is Must Be in Valid Range")]
        [Display(Name = "Plan")]

        public int PlanId { get; set; }

        [Range(1, 9000, ErrorMessage = "Member Is Must Be in Valid Range")]
        [Display(Name ="Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage ="StartDate is Required")]
        [Display(Name ="Start Date ")]
        [DataType(DataType.Date)]  //calender
        public DateTime StartDate { get; set; }







    }

}
