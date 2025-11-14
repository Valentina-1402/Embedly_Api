namespace VirtualAccountPortal.Core.Dtos.GenratedAccount
{
    public class GeneratedAccountResponse
    {
        public Guid Id { get; set; }
        public string? BusinessName { get; set; }
        public string AccountNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public DateTime DateCreated { get; set; }
    }

    public class GenerateAccountRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? BusinessName { get; set; }

        public string? PhoneNumber { get; set; }

        public string? EmailAddress { get; set; }

        public Guid? AccountId { get; set; }
    }

    public class GenerateAccountResponse
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? BusinessName { get; set; }

        public string? PhoneNumber { get; set; }
        public string? AccountNumber { get; set; }
        public string? EmailAddress { get; set; }
    }
}