using Microsoft.EntityFrameworkCore;
using VetImAPI.Data;
using VetImAPI.Entities;

namespace VetImAPI.Repositories;

public class Repository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly AppDbContext Context;

    public Repository(AppDbContext context)
    {
        Context = context;
    }

    //Базовый запрос
    protected virtual IQueryable<T> Query() => Context.Set<T>();

    public Task<List<T>> GetAllAsync(CancellationToken ct) =>
        Query().AsNoTracking().OrderBy(e => e.Id).ToListAsync(ct);

    public Task<T?> GetByIdAsync(int id, CancellationToken ct) =>
        Query().FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task AddAsync(T entity, CancellationToken ct)
    {
        Context.Set<T>().Add(entity);
        await Context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(T entity, CancellationToken ct)
    {
        Context.Set<T>().Update(entity);
        await Context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(T entity, CancellationToken ct)
    {
        Context.Set<T>().Remove(entity);
        await Context.SaveChangesAsync(ct);
    }
}
