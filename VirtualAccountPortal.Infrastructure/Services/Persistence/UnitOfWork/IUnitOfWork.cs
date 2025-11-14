namespace VirtualAccountPortal.Infrastructure.Services.Persistence.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IAccountRepository AccountRepository { get; }
        IAccountUserRepository AccountUserRepository { get; }
        IBranchRepository BranchesRepository { get; }
        IBranchRoleRepository BranchRoleRepository { get; }
        IRoleRepository RoleRepository { get; }
        IForgotPasswordRepository ForgotPasswordRepository { get; }
        IAdminUserRepository AdminUserRepository { get; }
        IInitiatorApproverRepository IInitiatorApproverRepository { get; }
        IAccountGeneratedRepository AccountGeneratedRepository { get; }
        IUploadFileRepository UploadFileRepository { get; }
        IPrefixRepository PrefixRepository { get; }
        ICustomerChargeRepository CustomerChargeRepository { get; }

        Task<int> CompletedAsync(string userName);
    }
}