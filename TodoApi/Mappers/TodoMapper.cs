using TodoApi.DTOs;
using TodoApi.Entities;

namespace TodoApi.Mappers;

public class TodoMapper : ITodoMapper
{
    public TodoDto ToDto(TodoEntity entity)
    {
        return new TodoDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            IsCompleted = entity.IsCompleted,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public TodoEntity ToEntity(CreateTodoDto dto)
    {
        var now = DateTime.UtcNow;
        return new TodoEntity
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = false,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public TodoEntity ToEntity(UpdateTodoDto dto, Guid id)
    {
        return new TodoEntity
        {
            Id = id,
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public IEnumerable<TodoDto> ToDtos(IEnumerable<TodoEntity> entities)
    {
        return entities.Select(ToDto);
    }
}