using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoDto>> GetAllTodosAsync();
    Task<TodoDto?> GetTodoByIdAsync(Guid id);
    Task<TodoDto> CreateTodoAsync(CreateTodoDto createTodoDto);
    Task<TodoDto?> UpdateTodoAsync(Guid id, UpdateTodoDto updateTodoDto);
    Task<bool> DeleteTodoAsync(Guid id);
}