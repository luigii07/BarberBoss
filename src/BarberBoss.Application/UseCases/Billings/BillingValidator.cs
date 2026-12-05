using BarberBoss.Communication.Requests;
using BarberBoss.Exception;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Billings;

public class BillingValidator : AbstractValidator<RequestBillingJson>
{
    public BillingValidator()
    {
        RuleFor(billing => billing.Date)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage(ResourceErrorMessages.DATE_CANNOT_BE_IN_THE_PAST);

        RuleFor(billing => billing.BarberName)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.NAME_EMPTY)
            .Must(barberName => barberName.Length >= 2 && barberName.Length <= 80)
            .When(billing => !string.IsNullOrWhiteSpace(billing.BarberName), ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.BARBER_NAME_BETWEEN_2_80);

        RuleFor(billing => billing.ClientName)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.CLIENT_NAME_EMPTY)
            .Must(clientName => clientName.Length >= 2 && clientName.Length <= 120)
            .When(billing => !string.IsNullOrWhiteSpace(billing.ClientName), ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.CLIENT_NAME_BETWEEN_2_120);

        RuleFor(billing => billing.ServiceName)
            .NotEmpty()
            .WithMessage(ResourceErrorMessages.SERVICE_NAME_EMPTY)
            .Must(serviceName => serviceName.Length >= 2 && serviceName.Length <= 120)
            .When(billing => !string.IsNullOrWhiteSpace(billing.ServiceName), ApplyConditionTo.CurrentValidator)
            .WithMessage(ResourceErrorMessages.SERVICE_NAME_BETWEEN_2_120);

        RuleFor(billing => billing.Amount)
            .GreaterThan(0)
            .WithMessage(ResourceErrorMessages.AMOUNT_MUST_BE_GREATER_THAN_ZERO);

        RuleFor(billing => billing.PaymentMethod)
            .IsInEnum()
            .WithMessage(ResourceErrorMessages.PAYMENT_TYPE_INVALID);

        RuleFor(billing => billing.Status)
            .IsInEnum()
            .WithMessage(ResourceErrorMessages.STATUS_INVALID);
    }
}
