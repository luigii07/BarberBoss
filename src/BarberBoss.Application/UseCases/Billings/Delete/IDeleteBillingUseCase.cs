namespace BarberBoss.Application.UseCases.Billings.Delete;

public interface IDeleteBillingUseCase
{
    Task Execute(string billingId);
}
