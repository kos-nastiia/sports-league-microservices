using Microsoft.EntityFrameworkCore;
using PlayersService.Models;

namespace PlayersService.Data;

public class PlayersDbContext : DbContext
{
    public PlayersDbContext(DbContextOptions<PlayersDbContext> options)
        : base(options)
    {
    }

    public DbSet<Player> Players => Set<Player>();
}
