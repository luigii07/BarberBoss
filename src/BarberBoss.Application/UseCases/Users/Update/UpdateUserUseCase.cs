using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Users;
using BarberBoss.Domain.Service;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using FluentValidation.Results;

namespace BarberBoss.Application.UseCases.Users.Update;

public class UpdateUserUseCase(
    IUsersUpdateOnlyRepository updateOnlyRepository,
    IUsersReadOnlyRepository readOnlyRepository,
    ILoggedUser loggedUser,
    IUnitOfWork unitOfWork) : IUpdateUserUseCase
{
    private readonly IUsersUpdateOnlyRepository _updateOnlyRepository = updateOnlyRepository;
    private readonly IUsersReadOnlyRepository _readOnlyRepository = readOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task Execute(RequestUpdateUserJson request)
    {
        var loggedUser = await _loggedUser.Get();

        await Validate(request, loggedUser.Email);

        var user = await _updateOnlyRepository.GetById(loggedUser.Id);

        user.Name = request.Name;
        user.Email = request.Email;

        await _unitOfWork.Commit();
    }

    private async Task Validate(RequestUpdateUserJson request, string currentEmail)
    {
        var result = new UpdateUserValidator().Validate(request);

        if (currentEmail.Equals(request.Email) is false)
        {
            var emailAlreadyUsed = await _readOnlyRepository.ExistUserWithEmail(request.Email);

            if (emailAlreadyUsed)
                result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.EMAIL_ALREADY_REGISTERED));
        }

        if (result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
