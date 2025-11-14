namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class GetTopCustomerDto
    {
        public string? AccountName { get; set; }
        public int AccountGenerated { get; set; }
        public decimal TotalBalance { get; set; }
        public int BranchesAdded { get; set; }
        public string? Prefix { get; set; }
    }
}