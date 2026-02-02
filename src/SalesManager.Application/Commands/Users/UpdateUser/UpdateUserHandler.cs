using AutoMapper;
using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Commands.Users.UpdateUser;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByIdAsync(request.Id);
        if (existingUser == null)
        {
            throw new KeyNotFoundException($"User with ID {request.Id} not found");
        }

        var userWithEmail = await _userRepository.GetByEmailAsync(request.Email);
        if (userWithEmail != null && userWithEmail.Id != request.Id)
        {
            throw new InvalidOperationException("Email already exists");
        }

        var validRoles = new[] { "Admin", "Seller" };
        if (!validRoles.Contains(request.Role))
        {
            throw new ArgumentException("Invalid role. Must be 'Admin' or 'Seller'");
        }

        existingUser.Email = request.Email;
        existingUser.FullName = request.FullName;
        existingUser.Role = request.Role;
        existingUser.IsActive = request.IsActive;

        await _userRepository.UpdateAsync(existingUser);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(existingUser);
    }
}
