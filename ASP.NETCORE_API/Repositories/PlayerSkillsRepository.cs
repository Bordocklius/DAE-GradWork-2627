using ASP.NETCORE_API.Data;

namespace ASP.NETCORE_API.Repositories
{
    public class PlayerSkillsRepository : RepositoryBase
    {
        public PlayerSkillsRepository(GameDBContext context) : base(context)
        {
        }
    }
}
