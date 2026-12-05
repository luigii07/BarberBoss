using BarberBoss.Communication.Requests;
using BarberBoss.Exception;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Users.Register;

public class RegisterUserValidator : AbstractValidator<RequestRegisterUserJson>
{
    public RegisterUserValidator()
    {
        RuleFor(user => user.Name)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.NAME_EMPTY)
            .Must(name => name.Trim().Length >= 2)
            .When(user => string.IsNullOrWhiteSpace(user.Name) is false, ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.NAME_MIN_2_CHARACTERS);

        RuleFor(user => user.Email)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.EMAIL_EMPTY)
            .EmailAddress()
            .When(user => string.IsNullOrWhiteSpace(user.Email) is false, ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.EMAIL_INVALID);

        RuleFor(user => user.Password)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.PASSWORD_EMPTY)
            .Must(password => password.Trim().Length >= 6)
            .When(user => string.IsNullOrWhiteSpace(user.Password) is false, ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.PASSWORD_MIN_6_CHARACTERS);
    }
}
