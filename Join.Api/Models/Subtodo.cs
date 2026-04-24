using System.Text.Json.Serialization;

namespace Join.Api.Models;

public class Subtodo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsComplete { get; set; }  = false;
    
    public int TodoId { get; set; }
    
    [JsonIgnore]
    public Todo? Todo { get; set; }
}