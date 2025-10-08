using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Users;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Users;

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
        // Verifica se o usuário existe
        var existingUser = await _userRepository.GetByIdAsync(request.Id);
        if (existingUser == null)
        {
            throw new KeyNotFoundException($"User with ID {request.Id} not found");
        }

        // Verifica se o email já está em uso por outro usuário
        var userWithEmail = await _userRepository.GetByEmailAsync(request.Email);
        if (userWithEmail != null && userWithEmail.Id != request.Id)
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Validação de role
        var validRoles = new[] { "Admin", "Seller" };
        if (!validRoles.Contains(request.Role))
        {
            throw new ArgumentException("Invalid role. Must be 'Admin' or 'Seller'");
        }

        // Atualiza as propriedades (Username e PasswordHash não são atualizados aqui)
        existingUser.Email = request.Email;
        existingUser.FullName = request.FullName;
        existingUser.Role = request.Role;
        existingUser.IsActive = request.IsActive;

        await _userRepository.UpdateAsync(existingUser);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(existingUser);
    }
}

