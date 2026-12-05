using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Users;
using BarberBoss.Domain.Security.Cryptography;
using BarberBoss.Domain.Service;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using FluentValidation.Results;

namespace BarberBoss.Application.UseCases.Users.ChangePassword;

public class ChangePasswordUseCase(
    ILoggedUser loggedUser,
    IPasswordEncrypter passwordEncrypter,
    IUsersUpdateOnlyRepository updateOnlyRepository,
    IUnitOfWork unitOfWork) : IChangePasswordUseCase
{
    private readonly ILoggedUser _loggedUser = loggedUser;
    private readonly IPasswordEncrypter _passwordEncrypter = passwordEncrypter;
    private readonly IUsersUpdateOnlyRepository _updateOnlyRepository = updateOnlyRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task Execute(RequestChangePasswordJson request)
    {
        var loggedUser = await _loggedUser.Get();

        await Validate(request, loggedUser);

        var user = await _updateOnlyRepository.GetById(loggedUser.Id);

        user.Password = _passwordEncrypter.Encrypt(request.NewPassword);

        await _unitOfWork.Commit();
    }

    private async Task Validate(RequestChangePasswordJson request, User user)
    {
        var result = new ChangePasswordValidator().Validate(request);

        var passwordMatch = _passwordEncrypter.Verify(request.Password, user.Password);

        if (passwordMatch is false)
        {
            result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.PASSWORD_DIFFERENT_CURRENT_PASSWORD));
        }

        if (result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
