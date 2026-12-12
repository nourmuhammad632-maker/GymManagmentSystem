using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberShipViewModels;
using GymManagmentSystem.ViewModels.MemberViewModels;
using GymManagmentSystem.ViewModels.TrainerViewModels;

namespace GymManagmentSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapMembership();

        }



        #region Mapping For Member
        private void MapMember()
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
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
                .ForMember(dst => dst.PlanName, options => options.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dst => dst.MemberShipStartDate, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dst => dst.MemberShipEndDate, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dst => dst.MemberShipStatus, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));


            CreateMap<CreateViewModel, Member>()
                    .ForMember(dest => dest.Adress, options => options.MapFrom(src => new Address()

                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street


                    }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Adress.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Adress.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Adress.City));
            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dst) =>
                {
                    dst.Adress.City = src.City;
                    dst.Adress.Street = src.Street;
                    dst.Adress.BuildingNumber = src.BuildingNumber;

                });
        }
        #endregion

            #region Mapping for Trainer
             private void MapTrainer()
                {
            //for index
                 CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dst => dst.Speciality, options => options.MapFrom(src => src.Specialites.ToString()))

                .ForMember(dst => dst.Address, opt => opt.MapFrom(src =>$"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"));
            //for details

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dst => dst.Speciality, options => options.MapFrom(src => src.Specialites.ToString()))
                .ForMember(dest => dest.Gender,
            opt => opt.MapFrom(src => src.Gender.ToString()))

        .ForMember(dest => dest.DateOfBirth,
            opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))

        .ForMember(dest => dest.Address,
            opt => opt.MapFrom(src =>
                $"{src.Adress.BuildingNumber} - {src.Adress.Street} - {src.Adress.City}"));

            // Create
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Adress,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        Street = src.Street,
                        City = src.City
                    }));



            // Get trainer for Edit
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber,
                    opt => opt.MapFrom(src => src.Adress.BuildingNumber))

                .ForMember(dest => dest.Street,
                    opt => opt.MapFrom(src => src.Adress.Street))

                .ForMember(dest => dest.City,
                    opt => opt.MapFrom(src => src.Adress.City));

            // Update
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .AfterMap((src, dest) =>
                {
                    dest.Adress.BuildingNumber = src.BuildingNumber;
                    dest.Adress.Street = src.Street;
                    dest.Adress.City = src.City;
                });

        }
        #endregion

        #region Mapping For Membership 
        private void MapMembership()
        {
            CreateMap<MemberShip, MemberShipViewModel>();//flatting
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

        }
        #endregion

    }
    }

