using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class InitiatorApproverRepository : GenericRepository<InitiatorApproverAuditLog>, IInitiatorApproverRepository
    {
        public InitiatorApproverRepository(AppDbContext context) : base(context)
        {
        }
    }
}