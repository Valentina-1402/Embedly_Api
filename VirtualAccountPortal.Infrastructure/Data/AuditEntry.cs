using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Data
{
    public class AuditEntry
    {
        public AuditEntry(EntityEntry entry)
        {
            Entry = entry;
        }

        public EntityEntry Entry { get; }
        public string UserName { get; set; }
        public string TableName { get; set; }
        public string ActivityDescription { get; set; }
        public string ApplicationModuleName { get; set; }
        public string ClientMachineIPAddress { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public AuditType AuditType { get; set; }
        public List<string> ChangedColumns { get; } = new List<string>();

        public Audit ToAudit()
        {
            var audit = new Audit();
            audit.UserName = UserName;
            audit.Type = AuditType.ToString();
            audit.TableName = TableName;
            audit.DateTime = DateTime.UtcNow;
            audit.PrimaryKey = JsonConvert.SerializeObject(KeyValues);
            audit.OldValues = OldValues.Count == 0 ? null : JsonConvert.SerializeObject(OldValues);
            audit.NewValues = NewValues.Count == 0 ? null : JsonConvert.SerializeObject(NewValues);
            audit.AffectedColumns = ChangedColumns.Count == 0 ? null : JsonConvert.SerializeObject(ChangedColumns);
            audit.ActivityDescription = ActivityDescription;
            audit.ApplicationModuleName = ApplicationModuleName;
            audit.ClientMachineIPAddress = ClientMachineIPAddress;
            return audit;
        }
    }
}