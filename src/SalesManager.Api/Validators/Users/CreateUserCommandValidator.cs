using FluentValidation;
using SalesManager.Api.Commands.Users;

namespace SalesManager.Api.Validators.Users;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("O nome de usuário é obrigatório")
            .MinimumLength(3).WithMessage("O nome de usuário deve ter pelo menos 3 caracteres")
            .MaximumLength(50).WithMessage("O nome de usuário deve ter no máximo 50 caracteres")
            .Matches(@"^[a-zA-Z0-9._-]+$").WithMessage("O nome de usuário deve conter apenas letras, números, pontos, hífens e underscores");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória")
            .MinimumLength(6).WithMessage("A senha deve ter pelo menos 6 caracteres")
            .MaximumLength(100).WithMessage("A senha deve ter no máximo 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório")
            .EmailAddress().WithMessage("O e-mail deve ser válido")
            .MaximumLength(100).WithMessage("O e-mail deve ter no máximo 100 caracteres");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("O nome completo é obrigatório")
            .MinimumLength(3).WithMessage("O nome completo deve ter pelo menos 3 caracteres")
            .MaximumLength(100).WithMessage("O nome completo deve ter no máximo 100 caracteres");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("O papel (role) é obrigatório")
            .Must(role => role == "Admin" || role == "Seller")
            .WithMessage("O papel deve ser 'Admin' ou 'Seller'");
    }
}

