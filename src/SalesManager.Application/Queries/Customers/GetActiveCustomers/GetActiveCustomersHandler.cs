using AutoMapper;
using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Queries.Customers.GetActiveCustomers;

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
