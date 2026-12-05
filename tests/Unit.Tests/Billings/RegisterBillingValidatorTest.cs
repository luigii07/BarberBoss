using BarberBoss.Application.UseCases.Billings;
using BarberBoss.Communication.Enums;
using BarberBoss.Exception;
using CommomUtilitiesTest.Requests;
using Shouldly;

namespace Validators.Tests.Billings;

public class RegisterBillingValidatorTest
{
    [Fact]
    public void Success()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Error_Date_In_The_Past()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.DATE_CANNOT_BE_IN_THE_PAST);
    }

    [Fact]
    public void Success_Date_Today()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.Date = DateOnly.FromDateTime(DateTime.UtcNow);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Error_BarberName_Empty(string barberName)
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.BarberName = barberName;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.NAME_EMPTY);
    }

    [Fact]
    public void Error_BarberName_To_Short()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.BarberName = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.BARBER_NAME_BETWEEN_2_80);
    }

    [Fact]
    public void Error_BarberName_To_Long()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.BarberName = new string('a', 81);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.BARBER_NAME_BETWEEN_2_80);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Error_ClientName_Empty(string clientName)
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.ClientName = clientName;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.CLIENT_NAME_EMPTY);
    }

    [Fact]
    public void Error_ClientName_To_Short()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.ClientName = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.CLIENT_NAME_BETWEEN_2_120);
    }

    [Fact]
    public void Error_ClientName_To_Long()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.ClientName = new string('a', 121);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.CLIENT_NAME_BETWEEN_2_120);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Error_ServiceName_Empty(string serviceName)
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.ServiceName = serviceName;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.SERVICE_NAME_EMPTY);
    }

    [Fact]
    public void Error_ServiceName_To_Short()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.ServiceName = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.SERVICE_NAME_BETWEEN_2_120);
    }

    [Fact]
    public void Error_ServiceName_To_Long()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.ServiceName = new string('a', 121);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.SERVICE_NAME_BETWEEN_2_120);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Error_Amount_Not_Greater_Than_Zero(decimal amount)
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.Amount = amount;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.AMOUNT_MUST_BE_GREATER_THAN_ZERO);
    }

    [Fact]
    public void Error_PaymentMethod_Invalid()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.PaymentMethod = (PaymentMethod)999;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.PAYMENT_TYPE_INVALID);
    }

    [Fact]
    public void Error_Status_Invalid()
    {
        var request = RequestBillingJsonBuilder.Build();
        var validator = new BillingValidator();

        request.Status = (Status)999;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem().ErrorMessage.ShouldBe(ResourceErrorMessages.STATUS_INVALID);
    }
}
