using AutoMapper;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;

namespace Business.Profiles
{
    public class ShowroomProfiles : Profile
    {
        public ShowroomProfiles()
        {
            CreateMap<Product, ProductListItemDto>()
               .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
               .ForMember(dest => dest.SubCategoryName, opt => opt.MapFrom(src => src.SubCategory.Name))
               .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.SubCategory.Category.Name))
               .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Images.Any() ? src.Images.FirstOrDefault(x => x.IsCoverImage).ImageUrl : string.Empty));
        }
    }
}
