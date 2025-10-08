using FluentValidation;
using SalesManager.Api.Commands.Customers;

namespace SalesManager.Api.Validators.Customers;

public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O ID é obrigatório");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome é obrigatório")
            .MinimumLength(3).WithMessage("O nome deve ter pelo menos 3 caracteres")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório")
            .EmailAddress().WithMessage("O e-mail deve ser válido")
            .MaximumLength(100).WithMessage("O e-mail deve ter no máximo 100 caracteres");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("O telefone é obrigatório")
            .Matches(@"^\(?[1-9]{2}\)? ?(?:[2-8]|9[0-9])[0-9]{3}\-?[0-9]{4}$")
            .WithMessage("O telefone deve estar no formato válido (ex: (11) 98765-4321)");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("O endereço é obrigatório")
            .MaximumLength(200).WithMessage("O endereço deve ter no máximo 200 caracteres");

        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("A cidade deve ter no máximo 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.State)
            .Length(2).WithMessage("O estado deve ter exatamente 2 caracteres (sigla)")
            .When(x => !string.IsNullOrEmpty(x.State));

        RuleFor(x => x.ZipCode)
            .Matches(@"^\d{5}-?\d{3}$").WithMessage("O CEP deve estar no formato válido (ex: 12345-678)")
            .When(x => !string.IsNullOrEmpty(x.ZipCode));

        RuleFor(x => x.Country)
            .MaximumLength(50).WithMessage("O país deve ter no máximo 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Country));
    }
}

