using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Exceptions;
using VetImAPI.Mapping;
using VetImAPI.Repositories;

namespace VetImAPI.Services;

public interface IOwnerService
{
    Task<List<OwnerResponse>> GetAllAsync(CancellationToken ct);
    Task<OwnerResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<OwnerResponse> CreateAsync(OwnerRequest request, CancellationToken ct);
    Task<OwnerResponse> UpdateAsync(int id, OwnerRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class OwnerService : IOwnerService
{
    private readonly IOwnerRepository _owners;

    public OwnerService(IOwnerRepository owners)
    {
        _owners = owners;
    }

    public async Task<List<OwnerResponse>> GetAllAsync(CancellationToken ct)
    {
        var owners = await _owners.GetAllAsync(ct);
        return owners.Select(o => o.ToResponse()).ToList();
    }

    public async Task<OwnerResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var owner = await FindAsync(id, ct);
        return owner.ToResponse();
    }

    public async Task<OwnerResponse> CreateAsync(OwnerRequest request, CancellationToken ct)
    {
        var owner = new Owner();
        owner.ApplyRequest(request);
        await _owners.AddAsync(owner, ct);
        return owner.ToResponse();
    }

    public async Task<OwnerResponse> UpdateAsync(int id, OwnerRequest request, CancellationToken ct)
    {
        var owner = await FindAsync(id, ct);
        owner.ApplyRequest(request);
        await _owners.UpdateAsync(owner, ct);
        return owner.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var owner = await FindAsync(id, ct);

        //Проверка: есть ли животные
        if (await _owners.HasAnimalsAsync(id, ct))
            throw new ConflictException("Нельзя удалить владельца, у которого есть животные.");

        await _owners.DeleteAsync(owner, ct);
    }

    private async Task<Owner> FindAsync(int id, CancellationToken ct) =>
        await _owners.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Владелец с id={id} не найден.");
}
