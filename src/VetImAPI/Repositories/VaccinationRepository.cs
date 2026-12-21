using Microsoft.EntityFrameworkCore;
using VetImAPI.Data;
using VetImAPI.Entities;

namespace VetImAPI.Repositories;

public interface IVaccinationRepository : IRepository<Vaccination>
{
    Task<List<Vaccination>> GetByAnimalAsync(int animalId, CancellationToken ct);
    Task<List<Vaccination>> GetOverdueAsync(DateOnly today, CancellationToken ct);
}

public class VaccinationRepository : Repository<Vaccination>, IVaccinationRepository
{
    public VaccinationRepository(AppDbContext context) : base(context)
    {
    }

    protected override IQueryable<Vaccination> Query() =>
        Context.Vaccinations.Include(v => v.Animal).Include(v => v.Vaccine);

    public Task<List<Vaccination>> GetByAnimalAsync(int animalId, CancellationToken ct) =>
        Query().AsNoTracking().Where(v => v.AnimalId == animalId).OrderBy(v => v.Id).ToListAsync(ct);

    //Просроченные прививки
    public Task<List<Vaccination>> GetOverdueAsync(DateOnly today, CancellationToken ct) =>
        Query().AsNoTracking()
            .Where(v => v.NextVaccinationDate < today
                && !Context.Vaccinations.Any(n => n.AnimalId == v.AnimalId
                    && n.VaccineId == v.VaccineId
                    && n.VaccinationDate > v.VaccinationDate))
            .OrderBy(v => v.NextVaccinationDate)
            .ToListAsync(ct);
}
