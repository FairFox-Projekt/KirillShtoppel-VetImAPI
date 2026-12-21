using Moq;
using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Exceptions;
using VetImAPI.Repositories;
using VetImAPI.Services;

namespace VetImAPI.Tests;

public class VaccinationServiceTests
{
    private readonly Mock<IVaccinationRepository> _vaccinations = new();
    private readonly Mock<IAnimalRepository> _animals = new();
    private readonly Mock<IVaccineRepository> _vaccines = new();
    private readonly VaccinationService _service;

    private readonly Animal _dog = new()
    {
        Id = 1, Species = "Dog", Name = "Rex", BirthDate = new DateOnly(2024, 1, 1), OwnerId = 1
    };

    private readonly Vaccine _rabies = new()
    {
        Id = 1, Name = "Rabies", Disease = "Rabies", TargetSpecies = new() { "Dog", "Cat" }, ValidityDays = 365
    };

    public VaccinationServiceTests()
    {
        _service = new VaccinationService(
            _vaccinations.Object, _animals.Object, _vaccines.Object, new FixedTimeProvider());

        _animals.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(_dog);
        _vaccines.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(_rabies);

        //Настройка репозитория прививок
        Vaccination? saved = null;
        _vaccinations.Setup(r => r.AddAsync(It.IsAny<Vaccination>(), It.IsAny<CancellationToken>()))
            .Callback<Vaccination, CancellationToken>((v, _) =>
            {
                v.Id = 10;
                v.Animal = _dog;
                v.Vaccine = _rabies;
                saved = v;
            })
            .Returns(Task.CompletedTask);
        _vaccinations.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => saved);
    }

    [Fact]
    public async Task Create_WithoutNextDate_CalculatesItFromVaccineValidity()
    {
        var request = new VaccinationRequest(1, 1, new DateOnly(2026, 6, 1), null, null);

        var result = await _service.CreateAsync(request, CancellationToken.None);

        Assert.Equal(new DateOnly(2027, 6, 1), result.NextVaccinationDate);
        Assert.Equal("Rex", result.AnimalName);
        Assert.Equal("Rabies", result.VaccineName);
    }

    [Fact]
    public async Task Create_WithNextDate_KeepsGivenDate()
    {
        var request = new VaccinationRequest(1, 1, new DateOnly(2026, 6, 1), new DateOnly(2026, 12, 1), "Booster");

        var result = await _service.CreateAsync(request, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 12, 1), result.NextVaccinationDate);
    }

    [Fact]
    public async Task Create_FutureDate_ThrowsBusinessRule()
    {
        var request = new VaccinationRequest(1, 1, FixedTimeProvider.Today.AddDays(1), null, null);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task Create_BeforeBirthDate_ThrowsBusinessRule()
    {
        var request = new VaccinationRequest(1, 1, new DateOnly(2023, 12, 31), null, null);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task Create_VaccineNotForAnimalSpecies_ThrowsBusinessRule()
    {
        _dog.Species = "Parrot";
        var request = new VaccinationRequest(1, 1, new DateOnly(2026, 6, 1), null, null);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task Create_SpeciesComparisonIgnoresCase()
    {
        _dog.Species = "dog";
        var request = new VaccinationRequest(1, 1, new DateOnly(2026, 6, 1), null, null);

        var result = await _service.CreateAsync(request, CancellationToken.None);

        Assert.Equal(10, result.Id);
    }

    [Fact]
    public async Task Create_NextDateNotAfterVaccinationDate_ThrowsBusinessRule()
    {
        var date = new DateOnly(2026, 6, 1);
        var request = new VaccinationRequest(1, 1, date, date, null);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task Create_UnknownAnimal_ThrowsBusinessRule()
    {
        var request = new VaccinationRequest(99, 1, new DateOnly(2026, 6, 1), null, null);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task GetById_Unknown_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_Unknown_ThrowsNotFoundAndDeletesNothing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99, CancellationToken.None));

        _vaccinations.Verify(r => r.DeleteAsync(It.IsAny<Vaccination>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetOverdue_AsksRepositoryWithTodayDate()
    {
        _vaccinations.Setup(r => r.GetOverdueAsync(FixedTimeProvider.Today, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Vaccination>
            {
                new()
                {
                    Id = 5, AnimalId = 1, Animal = _dog, VaccineId = 1, Vaccine = _rabies,
                    VaccinationDate = new DateOnly(2025, 1, 1), NextVaccinationDate = new DateOnly(2026, 1, 1)
                }
            });

        var result = await _service.GetOverdueAsync(CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(5, result[0].Id);
    }
}
