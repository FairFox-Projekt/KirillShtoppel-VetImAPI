using Microsoft.EntityFrameworkCore;
using VetImAPI.Data;
using VetImAPI.Entities;

namespace VetImAPI.Repositories;

public interface IAnimalRepository : IRepository<Animal>
{
    Task<List<Animal>> GetByOwnerAsync(int ownerId, CancellationToken ct);
}

public class AnimalRepository : Repository<Animal>, IAnimalRepository
{
    public AnimalRepository(AppDbContext context) : base(context)
    {
    }

    protected override IQueryable<Animal> Query() => Context.Animals.Include(a => a.Owner);

    public Task<List<Animal>> GetByOwnerAsync(int ownerId, CancellationToken ct) =>
        Query().AsNoTracking().Where(a => a.OwnerId == ownerId).OrderBy(a => a.Id).ToListAsync(ct);
}
