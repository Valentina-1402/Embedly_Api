using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class BranchRoleRepository : GenericRepository<BranchRoles>, IBranchRoleRepository
    {
        public BranchRoleRepository(AppDbContext context) : base(context)
        {
        }
    }
}