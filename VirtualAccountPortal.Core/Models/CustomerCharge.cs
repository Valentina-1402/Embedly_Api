using VirtualAccountPortal.Shared.Abstraction;

namespace VirtualAccountPortal.Core.Models
{
    public class CustomerCharge : BaseEntity
    {
        public string? Fintech { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? CapAmount { get; set; }
        public string? SettlementAccountNumber { get; set; }
    }
}