using FluentValidation;
using Lexlume.Application.BusinessLogic.Users.Commands;
using Lexlume.Application.Extensions;

namespace Lexlume.Application.BusinessLogic.Users.Validators;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(_ => _.User.Username)
            .Required();

        RuleFor(_ => _.User.Password)
            .Required();
    }
}