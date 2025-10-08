using FluentValidation;
using SalesManager.Api.Commands.Auth;

namespace SalesManager.Api.Validators.Auth;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("O nome de usuário é obrigatório")
            .MinimumLength(3).WithMessage("O nome de usuário deve ter pelo menos 3 caracteres")
            .MaximumLength(50).WithMessage("O nome de usuário deve ter no máximo 50 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória")
            .MinimumLength(3).WithMessage("A senha deve ter pelo menos 3 caracteres");
    }
}

