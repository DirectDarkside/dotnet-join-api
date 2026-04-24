using Join.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Join.Api.Data;

public class JoinDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<KanbanBoard> KanbanBoards { get; set; }
    public DbSet<Todo> Todos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Todo>()
            .HasOne(t => t.Board)
            .WithMany(b => b.Todos);
        
        // Todo: siehe Todo.cs
        // modelBuilder.Entity<Todo>()
        //     .HasOne(t => t.Author)
        //     .WithMany(t =>  t.Todos);
        
        modelBuilder.Entity<Todo>()
            .HasOne(t => t.Assignee)
            .WithMany(t=>t.Todos);

        modelBuilder.Entity<Subtodo>()
            .HasOne(t => t.Todo)
            .WithMany(t => t.Subtodos);

        modelBuilder.Entity<KanbanBoard>()
            .HasMany(b => b.Members)
            .WithMany(b => b.KanbanBoards);
    }
}