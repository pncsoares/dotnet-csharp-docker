using TodoApi.DTOs;
using TodoApi.Mappers;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;
    private readonly ITodoMapper _todoMapper;

    public TodoService(ITodoRepository todoRepository, ITodoMapper todoMapper)
    {
        _todoRepository = todoRepository;
        _todoMapper = todoMapper;
    }

    public async Task<IEnumerable<TodoDto>> GetAllTodosAsync()
    {
        var todos = await _todoRepository.GetAllAsync();
        return _todoMapper.ToDtos(todos);
    }

    public async Task<TodoDto?> GetTodoByIdAsync(Guid id)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        return todo == null ? null : _todoMapper.ToDto(todo);
    }

    public async Task<TodoDto> CreateTodoAsync(CreateTodoDto createTodoDto)
    {
        var todoEntity = _todoMapper.ToEntity(createTodoDto);
        var createdTodo = await _todoRepository.CreateAsync(todoEntity);
        return _todoMapper.ToDto(createdTodo);
    }

    public async Task<TodoDto?> UpdateTodoAsync(Guid id, UpdateTodoDto updateTodoDto)
    {
        var existingTodo = await _todoRepository.GetByIdAsync(id);
        if (existingTodo == null)
        {
            return null;
        }

        var todoEntity = _todoMapper.ToEntity(updateTodoDto, id);
        todoEntity.CreatedAt = existingTodo.CreatedAt; // Preserve original creation date
        
        var updatedTodo = await _todoRepository.UpdateAsync(todoEntity);
        return updatedTodo == null ? null : _todoMapper.ToDto(updatedTodo);
    }

    public async Task<bool> DeleteTodoAsync(Guid id)
    {
        return await _todoRepository.DeleteAsync(id);
    }
}