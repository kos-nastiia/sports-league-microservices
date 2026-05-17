namespace PlayersService.Models;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public int Age { get; set; }
    public string Position { get; set; } = default!;
    public string Country { get; set; } = default!;
    public DateTime JoinedDate { get; set; }
}
