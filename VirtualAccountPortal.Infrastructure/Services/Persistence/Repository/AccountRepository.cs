using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class AccountRepository : GenericRepository<Account>, IAccountRepository
    {
        public AccountRepository(AppDbContext context) : base(context)
        {
        }
    }
}