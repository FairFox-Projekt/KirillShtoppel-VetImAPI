using Microsoft.EntityFrameworkCore;
using VetImAPI.Data;
using VetImAPI.Entities;

namespace VetImAPI.Repositories;

public interface IOwnerRepository : IRepository<Owner>
{
    Task<bool> HasAnimalsAsync(int ownerId, CancellationToken ct);
}

public class OwnerRepository : Repository<Owner>, IOwnerRepository
{
    public OwnerRepository(AppDbContext context) : base(context)
    {
    }

    public Task<bool> HasAnimalsAsync(int ownerId, CancellationToken ct) =>
        Context.Animals.AnyAsync(a => a.OwnerId == ownerId, ct);
}
