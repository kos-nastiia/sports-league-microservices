using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamsService.Data;
using TeamsService.Models;
using TeamsService.DTOs;
using System.Net.Http.Json;

namespace TeamsService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly TeamsDbContext _context;
    private readonly IHttpClientFactory _clientFactory;

    public TeamsController(TeamsDbContext context, IHttpClientFactory clientFactory)
    {
        _context = context;
        _clientFactory = clientFactory;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeam([FromBody] Team team)
    {
        if (team == null)
        {
            return BadRequest("Team data is null.");
        }

        await _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTeamById), new { id = team.Id }, team);
    }

    [HttpPost("AddPlayer")]
    public async Task<IActionResult> AddPlayerToTeam([FromBody] TeamPlayerAssignmentDto assignment)
    {
        if (assignment == null)
        {
            return BadRequest("Assignment data is null.");
        }

        var teamExists = await _context.Teams.AnyAsync(t => t.Id == assignment.TeamId);
        if (!teamExists)
        {
            return NotFound(new { message = $"Team with ID {assignment.TeamId} does not exist." });
        }

        var alreadyAssigned = await _context.TeamPlayers
            .AnyAsync(tp => tp.TeamId == assignment.TeamId && tp.PlayerId == assignment.PlayerId);
            
        if (alreadyAssigned)
        {
            return BadRequest(new { message = "This player is already assigned to this team." });
        }

        var teamPlayer = new TeamPlayer
        {
            TeamId = assignment.TeamId,
            PlayerId = assignment.PlayerId
        };

        await _context.TeamPlayers.AddAsync(teamPlayer);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Player {assignment.PlayerId} successfully added to Team {assignment.TeamId}." });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTeamById(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        
        if (team == null)
        {
            return NotFound(new { message = $"Team with ID {id} was not found in the database. Please use POST route to create it first." });
        }

        var playerIds = await _context.TeamPlayers
            .Where(tp => tp.TeamId == id)
            .Select(tp => tp.PlayerId)
            .ToListAsync();

        var playerDtos = new List<PlayerDto>();

        if (playerIds.Any())
        {
            try
            {
                var client = _clientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7002/"); // Порт PlayersService

                foreach (var playerId in playerIds)
                {
                    var response = await client.GetAsync($"api/players/{playerId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var player = await response.Content.ReadFromJsonAsync<PlayerDto>();
                        if (player != null)
                        {
                            playerDtos.Add(player);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return Ok(new 
                { 
                    Id = team.Id,
                    Name = team.Name,
                    City = team.City,
                    Coach = team.Coach,
                    FoundedYear = team.FoundedYear,
                    HomeStadium = team.HomeStadium,
                    Note = "PlayersService is unreachable, but team exists.",
                    Players = new List<PlayerDto>() 
                });
            }
        }

        return Ok(new
        {
            Id = team.Id,
            Name = team.Name,
            City = team.City,
            Coach = team.Coach,
            FoundedYear = team.FoundedYear,
            HomeStadium = team.HomeStadium,
            Players = playerDtos
        });
    }
}