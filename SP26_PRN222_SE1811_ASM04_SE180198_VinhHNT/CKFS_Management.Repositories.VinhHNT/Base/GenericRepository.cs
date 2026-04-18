using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT.Base;

public class GenericRepository<T> where T : class
{
    protected readonly CKFSDbContext Context;

    public GenericRepository(CKFSDbContext context)
    {
        Context = context;
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await Context.Set<T>().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int? id)
    {
        return await Context.Set<T>().FindAsync(id);
    }

    public virtual async Task<int> CreateAsync(T entity)
    {
        Context.Add(entity);
        return await Context.SaveChangesAsync();
    }

    public virtual async Task<int> UpdateAsync(T entity)
    {
        Context.ChangeTracker.Clear();
        Context.Attach(entity).State = EntityState.Modified;
        return await Context.SaveChangesAsync();
    }

    public virtual async Task<bool> RemoveAsync(T entity)
    {
        Context.Remove(entity);
        await Context.SaveChangesAsync();
        return true;
    }
}
