namespace VirtualAccountPortal.Core.Dtos.Account
{
    public class DeclinePendingAccountRequestDto
    {
        [Required]
        public Guid AccountUserId { get; set; }

        [Required]
        public string ReasonForRejection { get; set; }
    }

    public class ApprovePendingAccountRequestDto
    {
        [Required]
        public Guid AccountUserId { get; set; }

        [Required]
        public string Token { get; set; }
    }

    public class ApprovePendingAccountRequestApprover
    {
        [Required]
        public Guid AccountUserId { get; set; }

        [Required]
        public string Token { get; set; }
    }
}