using TodoApi.DTOs;
using TodoApi.Entities;

namespace TodoApi.Mappers;

public interface ITodoMapper
{
    TodoDto ToDto(TodoEntity entity);
    TodoEntity ToEntity(CreateTodoDto dto);
    TodoEntity ToEntity(UpdateTodoDto dto, Guid id);
    IEnumerable<TodoDto> ToDtos(IEnumerable<TodoEntity> entities);
}