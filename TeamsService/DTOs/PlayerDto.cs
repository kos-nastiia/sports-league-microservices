namespace TeamsService.DTOs;

public class PlayerDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Position { get; set; } = default!;
}
