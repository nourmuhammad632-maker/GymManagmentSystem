namespace GymManagmentSystem.ViewModels.MemberViewModels
{
    public class MemberDetailsModel:MemberViewModel
    {
        public string ?PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MemberShipStartDate {  get; set; }
        public string ?MemberShipEndDate { get; set; }
        public string? DateOfBirth { get; set; } = default!;
        public string Address { get; set; }= default!;
    }
}
