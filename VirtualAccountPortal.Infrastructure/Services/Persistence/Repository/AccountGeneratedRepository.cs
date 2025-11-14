using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class AccountGeneratedRepository : GenericRepository<AccountGenerated>, IAccountGeneratedRepository
    {
        public AccountGeneratedRepository(AppDbContext context) : base(context)
        {
        }
    }
}