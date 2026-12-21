using Microsoft.EntityFrameworkCore;
using VetImAPI.Data;
using VetImAPI.Entities;

namespace VetImAPI.Repositories;

public interface IVaccineRepository : IRepository<Vaccine>
{
    Task<bool> IsUsedAsync(int vaccineId, CancellationToken ct);
}

public class VaccineRepository : Repository<Vaccine>, IVaccineRepository
{
    public VaccineRepository(AppDbContext context) : base(context)
    {
    }

    public Task<bool> IsUsedAsync(int vaccineId, CancellationToken ct) =>
        Context.Vaccinations.AnyAsync(v => v.VaccineId == vaccineId, ct);
}
