using System.ComponentModel.DataAnnotations;

namespace Join.Api.Models;

public class Avatar
{
    
    public Guid Id { get; set; }
    
    [MinLength(3)]
    public string Name { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string? Phone { get; set; } = string.Empty;
    
    public List<KanbanBoard> KanbanBoards = [];
    public List<Todo> AuthoredTodos = [];
    public List<Todo> AssignedTodos = [];
}