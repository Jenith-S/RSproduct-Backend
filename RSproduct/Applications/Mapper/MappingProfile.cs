using AutoMapper;
using RSproduct.Applications.DTOs;
using RSproduct.Domain.Enities;

namespace RSproduct.Applications.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
        }
    }
}
