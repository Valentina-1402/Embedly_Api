namespace VirtualAccountPortal.Core.Dtos.CustomerCharge
{
    public class CustomerChargeDto
    {
        public Guid Id { get; set; }
        public string? Fintech { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? CapAmount { get; set; }
        public string? SettlementAccountNumber { get; set; }
    }

    public class AddNewCustomerCharge
    {
        [Required]
        public string? Fintech { get; set; }

        public decimal? Charge { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? CapAmount { get; set; }
        public string? Service { get; set; }
        public string? SettlementAccountNumber { get; set; }
    }
}