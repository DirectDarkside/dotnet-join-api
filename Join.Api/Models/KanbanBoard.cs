using Microsoft.EntityFrameworkCore;

namespace Join.Api.Models;

public class KanbanBoard
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<Avatar> Members = [];
    public List<Todo> Todos = [];
    
}