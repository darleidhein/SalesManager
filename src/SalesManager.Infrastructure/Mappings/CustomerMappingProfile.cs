using AutoMapper;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Entities;

namespace SalesManager.Infrastructure.Mappings;

public class CustomerMappingProfile : Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<Customer, CustomerDto>();

        CreateMap<CustomerDto, Customer>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Sales, opt => opt.Ignore());
    }
}
