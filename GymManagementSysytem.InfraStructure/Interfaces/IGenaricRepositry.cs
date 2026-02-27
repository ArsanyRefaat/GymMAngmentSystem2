using GymManagementSysytem.InfraStructure.Enities;
using System.Linq.Expressions;

namespace GymManagementSysytem.InfraStructure.Interfaces;

public interface IGenaricRepositry<T> where T:BaseEntity
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetAsync(Expression<Func<T, bool>> filter,
        params Expression<Func<T, object>>[] includes);
    Task<bool> GetAnyAsync(Expression<Func<T, bool>> filter);

    Task AddAsync(T entity);
    bool UpdateAsync(T entity);
    Task<bool> DeleteAsync(int Id);

    Task<int> CountAsync(Expression<Func<T, bool>>? filter=null);
}
