using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Exceptions;
using VetImAPI.Mapping;
using VetImAPI.Repositories;

namespace VetImAPI.Services;

public interface IAnimalService
{
    Task<List<AnimalResponse>> GetAllAsync(int? ownerId, CancellationToken ct);
    Task<AnimalResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<AnimalResponse> CreateAsync(AnimalRequest request, CancellationToken ct);
    Task<AnimalResponse> UpdateAsync(int id, AnimalRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _animals;
    private readonly IOwnerRepository _owners;
    private readonly TimeProvider _time;

    public AnimalService(IAnimalRepository animals, IOwnerRepository owners, TimeProvider time)
    {
        _animals = animals;
        _owners = owners;
        _time = time;
    }

    public async Task<List<AnimalResponse>> GetAllAsync(int? ownerId, CancellationToken ct)
    {
        var animals = ownerId.HasValue
            ? await _animals.GetByOwnerAsync(ownerId.Value, ct)
            : await _animals.GetAllAsync(ct);
        return animals.Select(a => a.ToResponse()).ToList();
    }

    public async Task<AnimalResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var animal = await FindAsync(id, ct);
        return animal.ToResponse();
    }

    public async Task<AnimalResponse> CreateAsync(AnimalRequest request, CancellationToken ct)
    {
        await CheckRulesAsync(request, ct);

        var animal = new Animal();
        animal.ApplyRequest(request);
        await _animals.AddAsync(animal, ct);

        //Ответ с владельцем
        return (await FindAsync(animal.Id, ct)).ToResponse();
    }

    public async Task<AnimalResponse> UpdateAsync(int id, AnimalRequest request, CancellationToken ct)
    {
        var animal = await FindAsync(id, ct);
        await CheckRulesAsync(request, ct);

        animal.ApplyRequest(request);
        await _animals.UpdateAsync(animal, ct);

        return (await FindAsync(id, ct)).ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var animal = await FindAsync(id, ct);
        await _animals.DeleteAsync(animal, ct);
    }

    //Бизнес-правила
    private async Task CheckRulesAsync(AnimalRequest request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(_time.GetUtcNow().DateTime);
        if (request.BirthDate > today)
            throw new BusinessRuleException("Дата рождения не может быть в будущем.");

        if (await _owners.GetByIdAsync(request.OwnerId, ct) is null)
            throw new BusinessRuleException($"Владелец с id={request.OwnerId} не найден.");
    }

    private async Task<Animal> FindAsync(int id, CancellationToken ct) =>
        await _animals.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Животное с id={id} не найдено.");
}
