using ASP.NETCORE_API.Data;
using ASP.NETCORE_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCORE_API.Repositories
{
    public class PlayerSkillsRepository : RepositoryBase
    {
        public PlayerSkillsRepository(GameDBContext context) : base(context)
        {
        }

        public async Task<PlayerSkill?> GetPlayerSkillAsync(int playerId, int skillId)
        {
            return await _dbContext.PlayerSkills                
                .FirstOrDefaultAsync(ps => ps.PlayerId == playerId && ps.SkillId == skillId);
        }

        public async Task CreatePlayerSkillAsync(PlayerSkill playerSkill)
        {
            await _dbContext.PlayerSkills.AddAsync(playerSkill);
            await SaveChangesAsync();
        }

        public async Task UpdatePlayerSkillAsync(PlayerSkill playerSkill)
        {
            _dbContext.PlayerSkills.Update(playerSkill);
            await SaveChangesAsync();
        }
    }
}
