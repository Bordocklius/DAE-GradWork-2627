using ASP.NETCORE_API.Data;

namespace ASP.NETCORE_API.Repositories
{
    public class SkillsRepository : RepositoryBase
    {
        public SkillsRepository(GameDBContext context) : base(context)
        {
        }
    }
}
