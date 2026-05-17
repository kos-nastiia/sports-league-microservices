namespace TeamsService.DTOs;

public class TeamRosterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Coach { get; set; } = default!;
    public int FoundedYear { get; set; }
    public string HomeStadium { get; set; } = default!;
    public List<PlayerDto> Players { get; set; } = new();
}
