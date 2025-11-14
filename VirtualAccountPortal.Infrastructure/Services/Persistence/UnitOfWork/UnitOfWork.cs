namespace VirtualAccountPortal.Infrastructure.Services.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IAccountRepository AccountRepository { get; private set; }
        public IAccountUserRepository AccountUserRepository { get; private set; }

        public IBranchRepository BranchesRepository { get; private set; }

        public IBranchRoleRepository BranchRoleRepository { get; private set; }

        public IRoleRepository RoleRepository { get; private set; }
        public IForgotPasswordRepository ForgotPasswordRepository { get; private set; }
        public IAdminUserRepository AdminUserRepository { get; private set; }
        public IInitiatorApproverRepository IInitiatorApproverRepository { get; private set; }
        public IAccountGeneratedRepository AccountGeneratedRepository { get; private set; }
        public IUploadFileRepository UploadFileRepository { get; private set; }
        public IPrefixRepository PrefixRepository { get; private set; }
        public ICustomerChargeRepository CustomerChargeRepository { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            AccountRepository = new AccountRepository(_context);
            AccountUserRepository = new AccountUserRepository(_context);
            BranchesRepository = new BranchRepository(_context);
            BranchRoleRepository = new BranchRoleRepository(_context);
            RoleRepository = new RoleRepository(_context);
            ForgotPasswordRepository = new ForgotPasswordRepository(_context);
            AdminUserRepository = new AdminUserRepository(_context);
            IInitiatorApproverRepository = new InitiatorApproverRepository(_context);
            AccountGeneratedRepository = new AccountGeneratedRepository(_context);
            UploadFileRepository = new UploadFileRepository(_context);
            PrefixRepository = new PrefixRepository(_context);
            CustomerChargeRepository = new CustomerChargeRepository(_context);
        }

        public async Task<int> CompletedAsync(string userName)
        {
            return await _context.SaveChangeAsync(userName);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}