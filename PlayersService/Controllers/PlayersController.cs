using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlayersService.Data; 
using PlayersService.Models; 

namespace PlayersService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly PlayersDbContext _context;

    public PlayersController(PlayersDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePlayer([FromBody] Player player)
    {
        if (player == null)
        {
            return BadRequest("Player data is null.");
        }

        if (player.Id != 0)
        {
            var exists = await _context.Players.AnyAsync(p => p.Id == player.Id);
            if (exists)
            {
                return Conflict(new { message = $"Player with ID {player.Id} already exists." });
            }
        }

        await _context.Players.AddAsync(player);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPlayerById), new { id = player.Id }, player);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPlayerById(int id)
    {
        var player = await _context.Players.FindAsync(id);

        if (player == null)
        {
            return NotFound(new { message = $"Player with ID {id} was not found." });
        }

        return Ok(player);
    }
}
