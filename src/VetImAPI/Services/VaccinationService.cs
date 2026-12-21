using VetImAPI.Dtos;
using VetImAPI.Entities;
using VetImAPI.Exceptions;
using VetImAPI.Mapping;
using VetImAPI.Repositories;

namespace VetImAPI.Services;

public interface IVaccinationService
{
    Task<List<VaccinationResponse>> GetAllAsync(int? animalId, CancellationToken ct);
    Task<List<VaccinationResponse>> GetOverdueAsync(CancellationToken ct);
    Task<VaccinationResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<VaccinationResponse> CreateAsync(VaccinationRequest request, CancellationToken ct);
    Task<VaccinationResponse> UpdateAsync(int id, VaccinationRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class VaccinationService : IVaccinationService
{
    private readonly IVaccinationRepository _vaccinations;
    private readonly IAnimalRepository _animals;
    private readonly IVaccineRepository _vaccines;
    private readonly TimeProvider _time;

    public VaccinationService(
        IVaccinationRepository vaccinations,
        IAnimalRepository animals,
        IVaccineRepository vaccines,
        TimeProvider time)
    {
        _vaccinations = vaccinations;
        _animals = animals;
        _vaccines = vaccines;
        _time = time;
    }

    public async Task<List<VaccinationResponse>> GetAllAsync(int? animalId, CancellationToken ct)
    {
        var vaccinations = animalId.HasValue
            ? await _vaccinations.GetByAnimalAsync(animalId.Value, ct)
            : await _vaccinations.GetAllAsync(ct);
        return vaccinations.Select(v => v.ToResponse()).ToList();
    }

    public async Task<List<VaccinationResponse>> GetOverdueAsync(CancellationToken ct)
    {
        var vaccinations = await _vaccinations.GetOverdueAsync(Today(), ct);
        return vaccinations.Select(v => v.ToResponse()).ToList();
    }

    public async Task<VaccinationResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var vaccination = await FindAsync(id, ct);
        return vaccination.ToResponse();
    }

    public async Task<VaccinationResponse> CreateAsync(VaccinationRequest request, CancellationToken ct)
    {
        var nextDate = await CheckRulesAsync(request, ct);

        var vaccination = new Vaccination();
        Fill(vaccination, request, nextDate);
        await _vaccinations.AddAsync(vaccination, ct);

        //Ответ с животным и вакциной
        return (await FindAsync(vaccination.Id, ct)).ToResponse();
    }

    public async Task<VaccinationResponse> UpdateAsync(int id, VaccinationRequest request, CancellationToken ct)
    {
        var vaccination = await FindAsync(id, ct);
        var nextDate = await CheckRulesAsync(request, ct);

        Fill(vaccination, request, nextDate);
        await _vaccinations.UpdateAsync(vaccination, ct);

        return (await FindAsync(id, ct)).ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var vaccination = await FindAsync(id, ct);
        await _vaccinations.DeleteAsync(vaccination, ct);
    }

    //Бизнес-правила
    private async Task<DateOnly> CheckRulesAsync(VaccinationRequest request, CancellationToken ct)
    {
        var animal = await _animals.GetByIdAsync(request.AnimalId, ct)
            ?? throw new BusinessRuleException($"Животное с id={request.AnimalId} не найдено.");
        var vaccine = await _vaccines.GetByIdAsync(request.VaccineId, ct)
            ?? throw new BusinessRuleException($"Вакцина с id={request.VaccineId} не найдена.");

        if (request.VaccinationDate > Today())
            throw new BusinessRuleException("Дата прививки не может быть в будущем.");

        if (request.VaccinationDate < animal.BirthDate)
            throw new BusinessRuleException("Дата прививки не может быть раньше даты рождения животного.");

        if (!vaccine.TargetSpecies.Contains(animal.Species, StringComparer.OrdinalIgnoreCase))
            throw new BusinessRuleException($"Вакцина '{vaccine.Name}' не предназначена для вида '{animal.Species}'.");

        //Дата следующей прививки
        var nextDate = request.NextVaccinationDate
            ?? request.VaccinationDate.AddDays(vaccine.ValidityDays);

        if (nextDate <= request.VaccinationDate)
            throw new BusinessRuleException("Дата следующей прививки должна быть позже даты прививки.");

        return nextDate;
    }

    private static void Fill(Vaccination vaccination, VaccinationRequest request, DateOnly nextDate)
    {
        vaccination.AnimalId = request.AnimalId;
        vaccination.VaccineId = request.VaccineId;
        vaccination.VaccinationDate = request.VaccinationDate;
        vaccination.NextVaccinationDate = nextDate;
        vaccination.Note = request.Note?.Trim();
    }

    private DateOnly Today() => DateOnly.FromDateTime(_time.GetUtcNow().DateTime);

    private async Task<Vaccination> FindAsync(int id, CancellationToken ct) =>
        await _vaccinations.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Прививка с id={id} не найдена.");
}
