using AutoMapper;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Entities;

namespace SalesManager.Infrastructure.Mappings;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>();

        CreateMap<ProductDto, Product>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.SaleItems, opt => opt.Ignore());
    }
}
