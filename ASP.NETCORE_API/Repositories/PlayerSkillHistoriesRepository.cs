using ASP.NETCORE_API.Data;
using ASP.NETCORE_API.Models;

namespace ASP.NETCORE_API.Repositories
{
    public class PlayerSkillHistoriesRepository : RepositoryBase
    {
        public PlayerSkillHistoriesRepository(GameDBContext context) : base(context)
        {
        }

        public async Task CreatePlayerSkillHistoryAsync(PlayerSkillHistory history)
        {
            await _dbContext.PlayerSkillHistories.AddAsync(history);
            await SaveChangesAsync();
        }
    }
}
