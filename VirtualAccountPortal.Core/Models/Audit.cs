namespace VirtualAccountPortal.Core.Models
{
    public class Audit
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Type { get; set; }
        public string ActivityDescription { get; set; }
        public string ApplicationModuleName { get; set; }
        public string ClientMachineIPAddress { get; set; }
        public string TableName { get; set; }
        public DateTime DateTime { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? AffectedColumns { get; set; }
        public string PrimaryKey { get; set; }
    }
}