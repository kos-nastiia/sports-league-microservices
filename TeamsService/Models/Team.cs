namespace TeamsService.Models;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Coach { get; set; } = default!;
    public int FoundedYear { get; set; }
    public string HomeStadium { get; set; } = default!;
}
