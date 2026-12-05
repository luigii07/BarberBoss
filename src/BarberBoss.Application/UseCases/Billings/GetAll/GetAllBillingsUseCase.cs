using BarberBoss.Application.Mapping;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Pagination;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Domain.Service;

namespace BarberBoss.Application.UseCases.Billings.GetAll;

public class GetAllBillingsUseCase(
    ILoggedUser loggedUser,
    IBillingsReadOnlyRepository ReadOnlyRepository,
    MappingProfile mapper) : IGetAllBillingsUseCase
{
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IBillingsReadOnlyRepository _ReadOnlyRepository = ReadOnlyRepository;
    private readonly MappingProfile _mapper = mapper;

    public async Task<ResponseBillingsJson> Execute(RequestPaginationJson request)
    {
        var loggedUser = await _loggedUser.Get();

        var paginationParams = new PaginationParams
        {
            Page = request.Page,
            PageSize = request.PageSize,
        };

        var paginatedBillings = await _ReadOnlyRepository.GetAll(loggedUser, paginationParams);

        var response = new ResponseBillingsJson
        {
            Billings = [.. paginatedBillings.Items.Select(_mapper.MapToShort)],
            Page = paginatedBillings.Page,
            PageSize = paginatedBillings.PageSize,
            TotalPages = paginatedBillings.TotalPages,
            TotalRecords = paginatedBillings.TotalRecords,
        };

        return response;
    }
}
