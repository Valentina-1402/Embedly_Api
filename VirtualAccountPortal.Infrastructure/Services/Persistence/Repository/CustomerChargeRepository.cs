using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class CustomerChargeRepository : GenericRepository<CustomerCharge>, ICustomerChargeRepository
    {
        public CustomerChargeRepository(AppDbContext context) : base(context)
        {
        }
    }
}