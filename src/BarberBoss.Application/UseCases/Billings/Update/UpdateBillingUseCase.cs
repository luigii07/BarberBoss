using BarberBoss.Application.Mapping;
using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Domain.Service;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Billings.Update;

public class UpdateBillingUseCase(
    IBillingsUpdateOnlyRepository updateOnlyRepository,
    ILoggedUser loggedUser,
    IUnitOfWork unitOfWork,
    MappingProfile mapper) : IUpdateBillingUseCase
{
    private readonly IBillingsUpdateOnlyRepository _updateOnlyRepository = updateOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly MappingProfile _mapper = mapper;

    public async Task Execute(string billingId, RequestBillingJson request)
    {
        Validate(request);

        var loggedUser = await _loggedUser.Get();

        if (!Guid.TryParse(billingId, out var parsedBillingId))
        {
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);
        }

        var billing = await _updateOnlyRepository.GetById(parsedBillingId, loggedUser);
    
        if (billing is null)
        {
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);
        }

        _mapper.Map(request, billing);

        _updateOnlyRepository.Update(billing);

        await _unitOfWork.Commit();
    }

    private static void Validate(RequestBillingJson request)
    {
        var result = new BillingValidator().Validate(request);

        if (result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
