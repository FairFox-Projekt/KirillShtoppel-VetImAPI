using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Validators;

namespace VetImAPI.Tests;

public class ValidatorTests
{
    [Fact]
    public void Owner_ValidRequest_Passes()
    {
        var result = new OwnerRequestValidator().Validate(new OwnerRequest("Ivan Petrov", "+7 700 111 22 33", "Almaty"));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "+7 700 111 22 33", "Almaty")]
    [InlineData("Ivan", "abc", "Almaty")]
    [InlineData("Ivan", "+7 700 111 22 33", "")]
    public void Owner_InvalidRequest_Fails(string name, string phone, string address)
    {
        var result = new OwnerRequestValidator().Validate(new OwnerRequest(name, phone, address));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Animal_InvalidSexAndOwner_Fails()
    {
        var request = new AnimalRequest("Dog", "Husky", "Rex", new DateOnly(2024, 1, 1), (AnimalSex)5, 0);

        var result = new AnimalRequestValidator().Validate(request);

        Assert.Equal(2, result.Errors.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(4000)]
    public void Vaccine_InvalidValidity_Fails(int days)
    {
        var request = new VaccineRequest("Rabies", "Rabies", new List<string> { "Dog" }, days);

        Assert.False(new VaccineRequestValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Vaccine_NoSpecies_Fails()
    {
        var request = new VaccineRequest("Rabies", "Rabies", new List<string>(), 365);

        Assert.False(new VaccineRequestValidator().Validate(request).IsValid);
    }

    [Fact]
    public void Vaccination_ValidRequest_Passes()
    {
        var request = new VaccinationRequest(1, 1, new DateOnly(2026, 6, 1), null, "ok");

        Assert.True(new VaccinationRequestValidator().Validate(request).IsValid);
    }
}
