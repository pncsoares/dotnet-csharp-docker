using TodoApi.Entities;

namespace TodoApi.Repositories;

public interface ITodoRepository
{
    Task<IEnumerable<TodoEntity>> GetAllAsync();
    Task<TodoEntity?> GetByIdAsync(Guid id);
    Task<TodoEntity> CreateAsync(TodoEntity entity);
    Task<TodoEntity?> UpdateAsync(TodoEntity entity);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}