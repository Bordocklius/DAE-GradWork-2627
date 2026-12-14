using ASP.NETCORE_API.Data;
using ASP.NETCORE_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP.NETCORE_API.Repositories
{
    public class SkillsRepository : RepositoryBase
    {
        public SkillsRepository(GameDBContext context) : base(context)
        {
        }

        public async Task<Skill?> GetSkillAsync(int skillId)
        {
            return await _dbContext.Skills.FirstOrDefaultAsync(s => s.SkillId == skillId);
        }
    }
}
