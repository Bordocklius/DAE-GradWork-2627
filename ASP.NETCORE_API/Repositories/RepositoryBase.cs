using ASP.NETCORE_API.Data;

namespace ASP.NETCORE_API.Repositories
{
    public abstract class RepositoryBase
    {
        protected readonly GameDBContext _dbContext;
        
        protected RepositoryBase(GameDBContext context)
        {
            _dbContext = context;
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
