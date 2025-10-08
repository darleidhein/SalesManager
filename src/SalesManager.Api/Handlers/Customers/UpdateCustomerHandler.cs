using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Customers;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Customers;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateCustomerHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        // Verifica se o cliente existe
        var existingCustomer = await _customerRepository.GetByIdAsync(request.Id);
        if (existingCustomer == null)
        {
            throw new KeyNotFoundException($"Customer with ID {request.Id} not found");
        }

        // Verifica se o email já está em uso por outro cliente
        var customerWithEmail = await _customerRepository.GetByEmailAsync(request.Email);
        if (customerWithEmail != null && customerWithEmail.Id != request.Id)
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Atualiza as propriedades
        existingCustomer.Name = request.Name;
        existingCustomer.Email = request.Email;
        existingCustomer.Phone = request.Phone;
        existingCustomer.Address = request.Address;
        existingCustomer.City = request.City;
        existingCustomer.State = request.State;
        existingCustomer.ZipCode = request.ZipCode;
        existingCustomer.Country = request.Country;
        existingCustomer.IsActive = request.IsActive;

        await _customerRepository.UpdateAsync(existingCustomer);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CustomerDto>(existingCustomer);
    }
}

