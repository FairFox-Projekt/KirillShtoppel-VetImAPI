using Moq;
using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Exceptions;
using VetImAPI.Repositories;
using VetImAPI.Services;

namespace VetImAPI.Tests;

public class OwnerServiceTests
{
    private readonly Mock<IOwnerRepository> _owners = new();
    private readonly OwnerService _service;

    public OwnerServiceTests()
    {
        _service = new OwnerService(_owners.Object);
    }

    [Fact]
    public async Task Create_TrimsFieldsAndSaves()
    {
        var request = new OwnerRequest("  Ivan Petrov ", " +7 700 111 22 33 ", " Almaty ");

        var result = await _service.CreateAsync(request, CancellationToken.None);

        Assert.Equal("Ivan Petrov", result.FullName);
        Assert.Equal("Almaty", result.Address);
        _owners.Verify(r => r.AddAsync(It.IsAny<Owner>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_OwnerWithAnimals_ThrowsConflict()
    {
        var owner = new Owner { Id = 1 };
        _owners.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(owner);
        _owners.Setup(r => r.HasAnimalsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _service.DeleteAsync(1, CancellationToken.None));

        _owners.Verify(r => r.DeleteAsync(It.IsAny<Owner>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Delete_OwnerWithoutAnimals_Deletes()
    {
        var owner = new Owner { Id = 1 };
        _owners.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(owner);
        _owners.Setup(r => r.HasAnimalsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await _service.DeleteAsync(1, CancellationToken.None);

        _owners.Verify(r => r.DeleteAsync(owner, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_Unknown_ThrowsNotFound()
    {
        var request = new OwnerRequest("A", "12345", "B");

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(5, request, CancellationToken.None));
    }
}

public class AnimalServiceTests
{
    private readonly Mock<IAnimalRepository> _animals = new();
    private readonly Mock<IOwnerRepository> _owners = new();
    private readonly AnimalService _service;

    public AnimalServiceTests()
    {
        _service = new AnimalService(_animals.Object, _owners.Object, new FixedTimeProvider());
    }

    [Fact]
    public async Task Create_FutureBirthDate_ThrowsBusinessRule()
    {
        var request = new AnimalRequest("Dog", "Husky", "Rex", FixedTimeProvider.Today.AddDays(1), AnimalSex.Male, 1);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task Create_UnknownOwner_ThrowsBusinessRule()
    {
        var request = new AnimalRequest("Dog", "Husky", "Rex", new DateOnly(2024, 1, 1), AnimalSex.Male, 99);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request, CancellationToken.None));

        _animals.Verify(r => r.AddAsync(It.IsAny<Animal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAll_WithOwnerFilter_UsesOwnerQuery()
    {
        _animals.Setup(r => r.GetByOwnerAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Animal> { new() { Id = 3, Name = "Rex", OwnerId = 1 } });

        var result = await _service.GetAllAsync(1, CancellationToken.None);

        Assert.Single(result);
        _animals.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetById_Unknown_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99, CancellationToken.None));
    }
}
