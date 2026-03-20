using Generic_Crud.Entities.Models;

namespace Generic_Crud.DataAccess.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(Guid id);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task<bool> SoftDeleteAsync(Guid id);
}
