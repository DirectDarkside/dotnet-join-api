using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Join.Api.Models;

public class Todo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; }  = string.Empty;
    public DateTime DueDate { get; set; } = DateTime.UtcNow;
    public string Priority { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<Subtodo> Subtodos { get; set; } = [];
    
    
    public DateTime Created { get; set; }  = DateTime.UtcNow;
    public DateTime Updated { get; set; }   = DateTime.UtcNow;
    
    //Navigation
    public int BoardId { get; set; }
 
    // Todo: herausfinden, wie ich das lösen kann
    public Guid AuthorId { get; set; }

    // [ForeignKey(nameof(AuthorId))]
    public Avatar Author { get; set; } = null!;
    
    public Guid? AssigneeId { get; set; }
    
    // [ForeignKey(nameof(AssigneeId))]
    public Avatar? Assignee { get; set; }
    
    [JsonIgnore]
    public KanbanBoard? Board { get; set; }
    
    
}