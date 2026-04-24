using Join.Api.Data;
using Join.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Join.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController(JoinDbContext context) : ControllerBase
{
    private readonly JoinDbContext _context = context;

    [HttpGet]
    public async Task<IEnumerable<Todo>> GetTodos()
    {
        var todoList = await _context.Todos.ToListAsync();
        return todoList;
    }

    [HttpPost]
    public async Task<ActionResult<Todo>> CreateTodo(Todo todoItem)
    {
        _context.Todos.Add(todoItem);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetTodos), new { id = todoItem.Id }, todoItem);
    }
}