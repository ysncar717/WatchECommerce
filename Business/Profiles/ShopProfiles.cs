using AutoMapper;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;

namespace Business.Profiles
{
    public class ShopProfiles : Profile
    {
        public ShopProfiles()
        {
           
            CreateMap<Cart, CartDto>()
               .ForMember(dest => dest.CartItems, opt => opt.MapFrom(src => src.Items ?? new List<CartItem>()));

            
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : "Bilinmeyen Ürün"))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product != null ? src.Product.Price : 0))
                .ForMember(dest => dest.DiscountedPrice, opt => opt.MapFrom(src => src.Product != null ? (src.Product.Price * (100 - src.Product.DiscountRate) / 100) : 0))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
                    src.Product != null && src.Product.Images != null && src.Product.Images.Any()
                    ? (src.Product.Images.FirstOrDefault(x => x.IsCoverImage) ?? src.Product.Images.FirstOrDefault()).ImageUrl
                    : string.Empty)); 
        }
    }
}
