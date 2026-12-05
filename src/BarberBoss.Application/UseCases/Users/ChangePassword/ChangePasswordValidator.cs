using BarberBoss.Communication.Requests;
using BarberBoss.Exception;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Users.ChangePassword;

public class ChangePasswordValidator : AbstractValidator<RequestChangePasswordJson>
{
    public ChangePasswordValidator()
    {
        RuleFor(request => request.NewPassword)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.PASSWORD_EMPTY)
            .Must(password => password.Trim().Length >= 6)
            .When(user => string.IsNullOrWhiteSpace(user.Password) is false, ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.PASSWORD_MIN_6_CHARACTERS);
    }
}
