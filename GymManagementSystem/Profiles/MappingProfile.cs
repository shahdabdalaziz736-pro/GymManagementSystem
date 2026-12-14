using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Memberships;
using GymManagementSystem.ViewModels.Sessions;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementG04.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapMembership();
            MapSession();
        }


        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().Plan.Name))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().status))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().StartDate.ToString()))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberShips.FirstOrDefault().EndDate.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
           .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
            {
            BuildingNumber = src.BuildingNumber,
            City = src.City,
            Street = src.Street
           }));

            CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));


            CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(dest => dest.Name, options => options.Ignore())
            .AfterMap((src, dest) =>
            {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
            });
        }


        private void MapTrainer()
        {
       
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, options => options.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

        
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.HireDate, options => options.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

         
            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));


            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });
        }


        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>();
            CreateMap<Member, MemberSelectListViewModel>();   

            CreateMap<Plan, PlanSelectListViewModel>();      
        }


        private void MapSession()
        {
           
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, options => options.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Status, options => options.MapFrom(src =>
                    DateTime.Now < src.StartDate ? "Upcoming" :
                    DateTime.Now < src.EndDate ? "Ongoing" : "Completed"));

            CreateMap<CreateSessionViewModel, Session>();

           
            CreateMap<Session, UpdateSessionViewModel>();

            
            CreateMap<UpdateSessionViewModel, Session>();

            
            CreateMap<Trainer, TrainerSelectListViewModel>();
        }


    }
}