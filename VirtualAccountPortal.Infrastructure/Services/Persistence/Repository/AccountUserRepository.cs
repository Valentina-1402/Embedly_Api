using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class AccountUserRepository : GenericRepository<AccountUser>, IAccountUserRepository
    {
        public AccountUserRepository(AppDbContext context) : base(context)
        {
        }
    }
}