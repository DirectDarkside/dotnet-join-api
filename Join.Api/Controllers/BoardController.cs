using Join.Api.Data;
using Join.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Join.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BoardController(JoinDbContext context) : ControllerBase
{
    private readonly JoinDbContext _context = context;

    [HttpGet]
    public async Task<IEnumerable<KanbanBoard>> GetBoards()
    {
        return await _context.KanbanBoards.ToListAsync();
    }
    
    [HttpPost]
    public async Task<ActionResult<KanbanBoard>> CreateBoard(KanbanBoard board)
    {
        _context.KanbanBoards.Add(board);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBoards), new { id = board.Id }, board);
    }
}