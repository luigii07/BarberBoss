using BarberBoss.Application.Mapping;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Users;
using BarberBoss.Domain.Security.Cryptography;
using BarberBoss.Domain.Security.Token;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using FluentValidation.Results;

namespace BarberBoss.Application.UseCases.Users.Register;

public class RegisterUserUseCase(
    IUsersReadOnlyRepository readOnlyRepository,
    IUsersWriteOnlyRepository writeOnlyRepository,
    IUnitOfWork unitOfWork,
    IPasswordEncrypter encrypter,
    IAccessTokenGenerator tokenGenerator,
    MappingProfile mapper) : IRegisterUserUseCase
{
    private readonly IUsersReadOnlyRepository _readOnlyRepository = readOnlyRepository;
    private readonly IUsersWriteOnlyRepository _writeOnlyRepository = writeOnlyRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPasswordEncrypter _encrypter = encrypter;
    private readonly IAccessTokenGenerator _tokenGenerator = tokenGenerator;
    private readonly MappingProfile _mapper = mapper;

    public async Task<ResponseRegisteredUserJson> Execute(RequestRegisterUserJson request)
    {
        await Validate(request);

        var user = _mapper.Map(request);

        user.Password = _encrypter.Encrypt(user.Password);

        await _writeOnlyRepository.Add(user);
        await _unitOfWork.Commit();

        var response = new ResponseRegisteredUserJson
        {
            Name = user.Name,
            Token = _tokenGenerator.Generate(user)
        };

        return response;
    }

    private async Task Validate(RequestRegisterUserJson request)
    {
        var result = new RegisterUserValidator().Validate(request);

        var userAlreadyExists = await _readOnlyRepository.ExistUserWithEmail(request.Email);

        if (userAlreadyExists)
        {
            result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.EMAIL_ALREADY_REGISTERED));
        }

        if (result.IsValid is false)
        {
            var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
