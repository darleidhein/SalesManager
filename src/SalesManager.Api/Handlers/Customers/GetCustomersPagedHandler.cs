using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Customers;
using SalesManager.Domain.Common;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Customers;

public class GetCustomersPagedHandler : IRequestHandler<GetCustomersPagedQuery, PagedResult<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public GetCustomersPagedHandler(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<CustomerDto>> Handle(GetCustomersPagedQuery request, CancellationToken cancellationToken)
    {
        var pagedCustomers = await _customerRepository.GetPagedAsync(request.Page, request.PageSize);
        
        var customerDtos = _mapper.Map<IEnumerable<CustomerDto>>(pagedCustomers.Items);
        
        return new PagedResult<CustomerDto>(
            customerDtos,
            pagedCustomers.TotalCount,
            pagedCustomers.CurrentPage,
            pagedCustomers.PageSize
        );
    }
}

