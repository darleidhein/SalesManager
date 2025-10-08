using MediatR;
using SalesManager.Api.Commands.Customers;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Customers;

public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand, bool>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomerHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        // Verifica se o cliente existe
        var customer = await _customerRepository.GetByIdAsync(request.Id);
        if (customer == null)
        {
            throw new KeyNotFoundException($"Customer with ID {request.Id} not found");
        }

        // TODO: Considere fazer soft delete ao invés de hard delete
        // customer.IsActive = false;
        // await _customerRepository.UpdateAsync(customer);
        
        await _customerRepository.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}

