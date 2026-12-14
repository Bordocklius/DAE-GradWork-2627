using ASP.NETCORE_API.Data;

namespace ASP.NETCORE_API.Repositories
{
    public class PlayerSkillHistoriesRepository : RepositoryBase
    {
        public PlayerSkillHistoriesRepository(GameDBContext context) : base(context)
        {
        }
    }
}
