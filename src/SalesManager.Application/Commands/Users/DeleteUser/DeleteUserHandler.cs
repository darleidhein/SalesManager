using MediatR;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Commands.Users.DeleteUser;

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
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.Id} not found");
        }

        if (user.Role == "Admin")
        {
            var allUsers = await _userRepository.GetAllAsync();
            var adminCount = allUsers.Count(u => u.Role == "Admin" && u.IsActive);
            
            if (adminCount <= 1)
            {
                throw new InvalidOperationException("Cannot delete the last active admin user");
            }
        }

        await _userRepository.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
