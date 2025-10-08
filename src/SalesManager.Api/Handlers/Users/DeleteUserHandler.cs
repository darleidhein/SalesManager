using MediatR;
using SalesManager.Api.Commands.Users;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Users;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // Verifica se o usuário existe
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.Id} not found");
        }

        // Validação: não permitir deletar usuário Admin se for o último
        if (user.Role == "Admin")
        {
            var allUsers = await _userRepository.GetAllAsync();
            var adminCount = allUsers.Count(u => u.Role == "Admin" && u.IsActive);
            
            if (adminCount <= 1)
            {
                throw new InvalidOperationException("Cannot delete the last active admin user");
            }
        }

        // TODO: Considere fazer soft delete ao invés de hard delete
        // Importante pois o usuário pode ter histórico de vendas
        // user.IsActive = false;
        // await _userRepository.UpdateAsync(user);
        
        await _userRepository.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}

