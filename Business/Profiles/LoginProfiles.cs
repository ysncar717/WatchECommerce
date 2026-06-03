using Core.Concretes.Entities;
using Core.Concretes.DTOs;
using AutoMapper;

namespace Business.Profiles
{
    public class LoginProfiles : Profile
    {
        public LoginProfiles()
        {
            CreateMap<RegisterDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => "Belirtilmedi"))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => "00000"))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => "Türkiye"))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));
        }
    }
    
}
