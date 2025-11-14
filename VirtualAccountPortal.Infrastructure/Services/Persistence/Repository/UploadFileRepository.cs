using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.Repository
{
    public class UploadFileRepository : GenericRepository<UploadFile>, IUploadFileRepository
    {
        public UploadFileRepository(AppDbContext context) : base(context)
        {
        }
    }
}