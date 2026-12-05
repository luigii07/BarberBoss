using BarberBoss.Application.UseCases.Users.Register;
using BarberBoss.Exception;
using CommomUtilitiesTest.Requests;
using Shouldly;

namespace Validators.Tests.Users;

public class RegisterUserValidatorTest
{
    [Fact]
    public void Success()
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Error_Name_Empty(string name)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        request.Name = name;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.NAME_EMPTY);
    }

    [Theory]
    [InlineData(" l")]
    [InlineData("l ")]
    [InlineData("l  ")]
    public void Error_Name_To_Short(string email)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        request.Name = email;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.NAME_MIN_2_CHARACTERS);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Error_Email_Empty(string email)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        request.Email = email;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.EMAIL_EMPTY);
    }

    [Fact]
    public void Error_Email_Invalid()
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        request.Email = "email";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.EMAIL_INVALID);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Error_Password_Empty(string password)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        request.Password = password;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.PASSWORD_EMPTY);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("12")]
    [InlineData("123")]
    [InlineData("1234")]
    [InlineData("12345")]
    public void Error_Password_To_Short(string password)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        var validator = new RegisterUserValidator();

        request.Password = password;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.PASSWORD_MIN_6_CHARACTERS);
    }
}
