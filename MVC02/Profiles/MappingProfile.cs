using AutoMapper;
using MVC02.Entities;
using MVC02.ViewModels;
using MVC02.ViewModels.Membership;

namespace MVC02.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            MembershipMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>().
                ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender.ToString()));


            CreateMap<Member, MemberDetailsViewModel>().
                ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.City} - {src.Address.Street} - {src.Address.BuildingNumber}")).
                ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Select(m => m.Plan.Name).FirstOrDefault())).
                ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null)).
                ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null)).
                ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DOB.ToShortDateString())).
                ForMember(dest=>dest.MembershipStatus , opt=>opt.Ignore());

            CreateMap<CreateMemberViewModel, Member>().
                ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => new Address()
                {
                    City = src.City,
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber
                }));

            CreateMap<Member, EditMemberViewModel>().
                ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City)).
                    ForMember(dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street)).
                ForMember(dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber));

            CreateMap<EditMemberViewModel, Member>(). // important note
                ForMember(dest => dest.Name, opt => opt.Ignore()).AfterMap((src, dest) =>
                {
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.Address.BuildingNumber = src.BuildingNumber;

                    dest.UpdatedAt = DateTime.Now;
                });
                
            
            
         

            }

       private void MembershipMapping()
        {
            CreateMap<MemberShip, MembershipViewModel>().
                ForMember(dest => dest.MemberName,
                opt => opt.MapFrom(src => src.Member.Name)).
                ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.Plan.Name));

        }








        }
    }
