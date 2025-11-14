using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class RoleRepository : GenericRepository<Roles>, IRoleRepository
    {
        public RoleRepository(AppDbContext context) : base(context)
        {
        }
    }
}