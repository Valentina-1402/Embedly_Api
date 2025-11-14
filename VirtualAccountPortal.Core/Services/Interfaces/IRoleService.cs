using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IRoleService
    {
        Task<ServiceResponse<List<Roles>>> GetAllRoles();
    }
}