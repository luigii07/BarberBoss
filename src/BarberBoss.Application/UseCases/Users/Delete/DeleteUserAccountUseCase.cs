using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Users;
using BarberBoss.Domain.Service;

namespace BarberBoss.Application.UseCases.Users.Delete;

public class DeleteUserAccountUseCase(
    IUsersWriteOnlyRepository writeOnlyRepository,
    ILoggedUser loggedUser,
    IUnitOfWork unitOfWork) : IDeleteUserAccountUseCase
{
    private readonly IUsersWriteOnlyRepository _writeOnlyRepository = writeOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task Execute()
    {
        var user = await _loggedUser.Get();

        await _writeOnlyRepository.Delete(user);

        await _unitOfWork.Commit();
    }
}
