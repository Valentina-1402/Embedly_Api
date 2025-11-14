using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class PrefixRepository : GenericRepository<Prefix>, IPrefixRepository
    {
        public PrefixRepository(AppDbContext context) : base(context)
        {
        }
    }
}