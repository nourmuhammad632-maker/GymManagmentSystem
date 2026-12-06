using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberViewModels;

namespace GymManagmentSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //here we can define our  mapping configurations,ruleshoe to map

            CreateMap<Member, MemberViewModel>(); //will map all,expcet gender because it enum and mappde string

            //var membersDetailsToReturn = new MemberDetailsModel()
            //{
            //    Name = members.Name,//understand it convention
            //    Email = members.Email,//same as name
            //    Phone = members.Phone,//same as before
            //    Gender = members.Gender.ToString(),//simple and convention
            //    DateOfBirth = members.DateOfBith.ToShortDateString(),

            //    Address = $"{members.Adress.BuildingNumber}-{members.Adress.Street}-{members.Adress.City}",
            //    PlanName = members.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MemberShipStartDate = members.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MemberShipEndDate = members.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MemberShipStatus = members.MemberSubscriptions.FirstOrDefault()?.Status

            //};
            CreateMap<Member, MemberDetailsModel>()
                .ForMember(dest=>dest.Address,options=>options.MapFrom(src=>$"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
                .ForMember(dst=>dst.PlanName,options=>options.MapFrom(src=>src.MemberSubscriptions.Select(ms=>ms.Plan.Name).FirstOrDefault()))
                .ForMember(dst=>dst.MemberShipStartDate,options=>options.MapFrom(src=>src.MemberSubscriptions.Any()?src.MemberSubscriptions.First().StartDate.ToShortDateString():null))
                .ForMember(dst=>dst.MemberShipEndDate,options=>options.MapFrom(src=>src.MemberSubscriptions.Any()?src.MemberSubscriptions.First().EndDate.ToShortDateString():null))
                .ForMember(dst=>dst.MemberShipStatus,options=>options.MapFrom(src=>src.MemberSubscriptions.Any()?src.MemberSubscriptions.First().Status:null));


        }
    }
}
