using BarberBoss.Application.Mapping;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Domain.Service;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Billings.GetById;

public class GetBillingByIdUseCase(
    IBillingsReadOnlyRepository readOnlyRepository,
    ILoggedUser loggedUser,
    MappingProfile mapper) : IGetBillingByIdUseCase
{
    private readonly IBillingsReadOnlyRepository _readOnlyRepository = readOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly MappingProfile _mapper = mapper;

    public async Task<ResponseBillingJson> Execute(string billingId)
    {
        var loggedUser = await _loggedUser.Get();

        var billing = await _readOnlyRepository.GetById(loggedUser, billingId);

        if (billing is null)
        {
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);
        }

        var response = _mapper.MapToResponse(billing);

        return response;
    }
}
