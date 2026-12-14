using ASP.NETCORE_API.Data;
using ASP.NETCORE_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCORE_API.Repositories
{
    public class PlayersRepository : RepositoryBase
    {
        public PlayersRepository(GameDBContext context) : base(context)
        {
        }

        public async Task<List<Player>> GetPlayersAsync()
        {
            return await _dbContext.Players.ToListAsync();
        }

        public async Task<Player?> GetPlayerByIdAsync(int id)
        {
            return await _dbContext.Players
                .Include(p => p.PlayerSkills)
                .ThenInclude(ps => ps.Skill)
                .FirstOrDefaultAsync(p => p.PlayerId == id);
        }
    }
}
