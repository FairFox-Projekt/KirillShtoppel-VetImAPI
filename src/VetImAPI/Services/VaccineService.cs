using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Exceptions;
using VetImAPI.Mapping;
using VetImAPI.Repositories;

namespace VetImAPI.Services;

public interface IVaccineService
{
    Task<List<VaccineResponse>> GetAllAsync(CancellationToken ct);
    Task<VaccineResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<VaccineResponse> CreateAsync(VaccineRequest request, CancellationToken ct);
    Task<VaccineResponse> UpdateAsync(int id, VaccineRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class VaccineService : IVaccineService
{
    private readonly IVaccineRepository _vaccines;

    public VaccineService(IVaccineRepository vaccines)
    {
        _vaccines = vaccines;
    }

    public async Task<List<VaccineResponse>> GetAllAsync(CancellationToken ct)
    {
        var vaccines = await _vaccines.GetAllAsync(ct);
        return vaccines.Select(v => v.ToResponse()).ToList();
    }

    public async Task<VaccineResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var vaccine = await FindAsync(id, ct);
        return vaccine.ToResponse();
    }

    public async Task<VaccineResponse> CreateAsync(VaccineRequest request, CancellationToken ct)
    {
        var vaccine = new Vaccine();
        vaccine.ApplyRequest(request);
        await _vaccines.AddAsync(vaccine, ct);
        return vaccine.ToResponse();
    }

    public async Task<VaccineResponse> UpdateAsync(int id, VaccineRequest request, CancellationToken ct)
    {
        var vaccine = await FindAsync(id, ct);
        vaccine.ApplyRequest(request);
        await _vaccines.UpdateAsync(vaccine, ct);
        return vaccine.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var vaccine = await FindAsync(id, ct);

        //Проверка: есть ли прививки
        if (await _vaccines.IsUsedAsync(id, ct))
            throw new ConflictException("Нельзя удалить вакцину, по которой есть прививки.");

        await _vaccines.DeleteAsync(vaccine, ct);
    }

    private async Task<Vaccine> FindAsync(int id, CancellationToken ct) =>
        await _vaccines.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Вакцина с id={id} не найдена.");
}
