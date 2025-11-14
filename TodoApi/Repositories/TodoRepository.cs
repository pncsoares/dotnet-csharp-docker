using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Entities;

namespace TodoApi.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TodoEntity>> GetAllAsync()
    {
        return await _context.Todos.ToListAsync();
    }

    public async Task<TodoEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TodoEntity> CreateAsync(TodoEntity entity)
    {
        entity.Id = Guid.NewGuid(); // Generate new GUID
        _context.Todos.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TodoEntity?> UpdateAsync(TodoEntity entity)
    {
        var existingTodo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == entity.Id);
        if (existingTodo == null)
        {
            return null;
        }

        existingTodo.Title = entity.Title;
        existingTodo.Description = entity.Description;
        existingTodo.IsCompleted = entity.IsCompleted;
        existingTodo.UpdatedAt = entity.UpdatedAt;

        await _context.SaveChangesAsync();
        return existingTodo;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
        {
            return false;
        }

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Todos.AnyAsync(t => t.Id == id);
    }
}