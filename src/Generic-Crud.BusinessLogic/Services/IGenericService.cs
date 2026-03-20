using Generic_Crud.Entities.Common;
using Generic_Crud.Entities.Models;

namespace Generic_Crud.BusinessLogic.Services;

public interface IGenericService
{
    Task<OperationResult<IEnumerable<object>>> GetAllAsync(Type readDtoType, Type entityType);
    Task<OperationResult<object>> GetByIdAsync(Type readDtoType, Type entityType, Guid id);
    Task<OperationResult<object>> AddAsync(Type createDtoType, Type readDtoType, Type entityType, object dto);
    Task<OperationResult> UpdateAsync(Type updateDtoType, Type entityType, Guid id, object dto);
    Task<OperationResult> DeleteAsync(Type entityType, Guid id);
}
