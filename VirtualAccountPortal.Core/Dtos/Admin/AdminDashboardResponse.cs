namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class AdminDashboardResponse
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public decimal? TotalInflows { get; set; } = 0;
        public long AccountGenerated { get; set; }
    }
}