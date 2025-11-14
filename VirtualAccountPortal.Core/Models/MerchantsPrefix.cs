using Microsoft.EntityFrameworkCore;

namespace VirtualAccountPortal.Core.Models
{
    [Keyless]
    public class MerchantsPrefix
    {
        public string Fintech { get; set; }
        public string Prefix { get; set; }
        public string SettlementAccountNumber { get; set; }
    }
}