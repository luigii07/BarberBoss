using BarberBoss.Application.Mapping;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Service;

namespace BarberBoss.Application.UseCases.Users.Profile;

public class GetUserProfileUseCase(ILoggedUser loggedUser, MappingProfile mapper) : IGetUserProfileUseCase
{
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly MappingProfile _mapper = mapper;

    public async Task<ResponseUserProfileJson> Execute()
    {
        var user = await _loggedUser.Get();

        return _mapper.Map(user);
    }
}
