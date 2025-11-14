namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IBranchService
    {
        Task<ServiceResponse<string>> CreateBranch(CreateBranchDto request, string username);

        Task<ServiceResponse<List<GetBranchDto>>> GetBranchByAccountUserId(Guid accountUserId);

        Task<ServiceResponse<GetBranchDto>> GetBranchById(Guid id);

        Task<ServiceResponse<bool>> UpdateBranchRole(UpdateBranchRole request, string username);

        Task<ServiceResponse<bool>> DeleteBranchRole(UpdateBranchRole request, string username);
    }
}