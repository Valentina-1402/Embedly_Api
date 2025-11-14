using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class ForgotPasswordRepository : GenericRepository<ForgotPassword>, IForgotPasswordRepository
    {
        public ForgotPasswordRepository(AppDbContext context) : base(context)
        {
        }
    }
}