using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure
{
    public class AppDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public AppDbContext()
        {
        }

        public DbSet<AccountUser> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Audit> AuditLogs { get; set; }
        public DbSet<EmailToken> EmailTokens { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<BranchRoles> BranchRoles { get; set; }
        public DbSet<PhoneToken> PhoneTokens { get; set; }
        public DbSet<ForgotPassword> ForgotPasswords { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<InitiatorApproverAuditLog> InitiatorApproverAuditLogs { get; set; }
        public DbSet<AccountGenerated> AccountGenerated { get; set; }
        public DbSet<UploadFile> UploadeFiles { get; set; }
        public DbSet<Prefix> Prefixes { get; set; }
        public DbSet<EmailTemplates> EmailTemplates { get; set; }
        public DbSet<CustomerCharge> FintechTransactionFeeRecord { get; set; }
        public DbSet<EmbedlyConfig> EmbedlyConfig { get; set; }
        public DbSet<UserValidation> UserValidations { get; set; }
        public DbSet<MerchantsPrefix> MerchantsPrefix { get; set; }
        public DbSet<UsedPrefix> UsedPrefixes { get; set; }

        public virtual async Task<int> SaveChangeAsync(string userName)
        {
            OnBeforeSaveChanges(userName);
            var result = await base.SaveChangesAsync();
            return result;
        }

        private void OnBeforeSaveChanges(string userName)
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is Audit || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;
                var auditEntry = new AuditEntry(entry);

                if (userName == "Background-Notification")
                {
                    auditEntry.ApplicationModuleName = "";
                    auditEntry.ClientMachineIPAddress = "host-server";
                    auditEntry.ActivityDescription = $"{userName} just performed an action by calling the {auditEntry.ApplicationModuleName} endpoint";
                }
                else
                {
                    auditEntry.ApplicationModuleName = _httpContextAccessor.HttpContext.Request.RouteValues["action"].ToString();
                    auditEntry.ClientMachineIPAddress = _httpContextAccessor.HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
                    auditEntry.ActivityDescription = $"{userName} just performed an action by calling the {auditEntry.ApplicationModuleName} endpoint";
                }
                auditEntry.TableName = entry.Entity.GetType().Name;
                auditEntry.UserName = userName;
                auditEntries.Add(auditEntry);
                foreach (var property in entry.Properties)
                {
                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue;
                        continue;
                    }
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.AuditType = AuditType.Create;
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            break;

                        case EntityState.Deleted:
                            auditEntry.AuditType = AuditType.Delete;
                            auditEntry.OldValues[propertyName] = property.OriginalValue;
                            break;

                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                auditEntry.ChangedColumns.Add(propertyName);
                                auditEntry.AuditType = AuditType.Update;
                                auditEntry.OldValues[propertyName] = property.OriginalValue;
                                auditEntry.NewValues[propertyName] = property.CurrentValue;
                            }
                            break;
                    }
                }
            }
            foreach (var auditEntry in auditEntries)
            {
                AuditLogs.Add(auditEntry.ToAudit());
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                optionsBuilder.UseNpgsql(config);
            }
        }
    }
}