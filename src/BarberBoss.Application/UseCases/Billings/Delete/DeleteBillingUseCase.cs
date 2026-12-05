using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Domain.Service;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Billings.Delete;

public class DeleteBillingUseCase(
    IBillingsReadOnlyRepository readOnlyRepository,
    IBillingsWriteOnlyRepository writeOnlyRepository,
    ILoggedUser loggedUser,
    IUnitOfWork unitOfWork) : IDeleteBillingUseCase
{
    private readonly IBillingsReadOnlyRepository _readOnlyRepository = readOnlyRepository;
    private readonly IBillingsWriteOnlyRepository _writeOnlyRepository = writeOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task Execute(string billingId)
    {
        var user = await _loggedUser.Get();

        var billing = await _readOnlyRepository.GetById(user, billingId);

        if (billing is null)
        {
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);
        }

        _writeOnlyRepository.Delete(billing);

        await _unitOfWork.Commit();
    }
}
