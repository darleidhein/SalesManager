using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Customers;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Customers;

public class GetActiveCustomersHandler : IRequestHandler<GetActiveCustomersQuery, IEnumerable<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public GetActiveCustomersHandler(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CustomerDto>> Handle(GetActiveCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetActiveCustomersAsync();
        return _mapper.Map<IEnumerable<CustomerDto>>(customers);
    }
}
