using BarberBoss.Application.Mapping;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Domain.Service;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Billings.Register;

public class RegisterBillingUseCase(
    IBillingsWriteOnlyRepository writeOnlyRepository,
    ILoggedUser loggedUser,
    IUnitOfWork unitOfWork,
    MappingProfile mapper) : IRegisterBillingUseCase
{
    private readonly IBillingsWriteOnlyRepository _writeOnlyRepository = writeOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly MappingProfile _mapper = mapper;

    public async Task<ResponseRegisteredBillingJson> Execute(RequestBillingJson request)
    {
        Validate(request);

        var loggedUser = await _loggedUser.Get();

        var billing = _mapper.Map(request);

        billing.UserId = loggedUser.Id;

        await _writeOnlyRepository.Add(billing);
        await _unitOfWork.Commit();

        return _mapper.Map(billing);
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
