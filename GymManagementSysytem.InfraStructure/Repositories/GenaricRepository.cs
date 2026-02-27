using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class GenaricRepository<T> : 
    IGenaricRepositry<T> where T : BaseEntity
{
    private readonly GymDbContext context;
    private readonly DbSet<T> dbset;
    public GenaricRepository(GymDbContext dbContext)
    {
        context = dbContext;
        dbset = context.Set<T>();
    }

    
    public async Task AddAsync(T entity)
    {
        dbset.Add(entity);


    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? filter=null)
    {
        IQueryable<T> query = dbset.AsQueryable();
       return filter is null ? await query.CountAsync() : await query.CountAsync(filter);


    }

    public async Task<bool> DeleteAsync(int Id)
    {
        
        var entity = await context.Set<T>().FindAsync(Id);
        if (entity is null)
        {
            return false;
        }
        dbset.Remove(entity);
        return true;
    }
    

    public async Task<List<T>> GetAllAsync()
    {
        return await dbset.ToListAsync();
    }

    public async Task<bool> GetAnyAsync(Expression<Func<T, bool>> filter)
    {

        return await dbset.AnyAsync(filter);
    }

    public async Task<T?> GetAsync(Expression<Func<T,bool>> filter, params Expression<Func<T, 
        object>>[] includes)
    {
        IQueryable<T> query = dbset.AsQueryable();

        query = query.Where(filter);
        
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        
        return await query.FirstOrDefaultAsync(filter);
    }

    public bool UpdateAsync(T entity)
    {
        dbset.Update(entity);


        return true;
    }
}
