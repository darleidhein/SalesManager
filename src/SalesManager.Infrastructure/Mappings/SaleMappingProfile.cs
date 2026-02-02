using AutoMapper;
using SalesManager.Application.DTOs;
using SalesManager.Domain.Entities;

namespace SalesManager.Infrastructure.Mappings;

public class SaleMappingProfile : Profile
{
    public SaleMappingProfile()
    {
        CreateMap<Sale, SaleDto>()
            .ForMember(dest => dest.SaleItems, opt => opt.MapFrom(src => src.SaleItems))
            .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer))
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));

        CreateMap<SaleItem, SaleItemDto>();

        CreateMap<SaleDto, Sale>()
            .ForMember(dest => dest.Customer, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.SaleItems, opt => opt.Ignore());
    }
}
