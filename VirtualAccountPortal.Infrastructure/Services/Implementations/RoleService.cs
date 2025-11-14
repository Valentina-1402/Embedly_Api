using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResponse<List<Roles>>> GetAllRoles()
        {
            var response = new List<Roles>();

            var res = new ServiceResponse<List<Roles>>();

            var getRoles = await _unitOfWork.RoleRepository.GetAll();
            foreach (var role in getRoles)
            {
                response.Add(role);
            }
            res.Data = response;
            return res;
        }
    }
}