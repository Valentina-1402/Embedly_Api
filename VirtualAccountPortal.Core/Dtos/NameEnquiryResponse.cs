namespace VirtualAccountPortal.Core.Dtos
{
    public class NameEnquiryResponse
    {
        public Content Content { get; set; }
        public object Error { get; set; }
        public bool HasError { get; set; }
        public string ErrorMessage { get; set; }
        public string Message { get; set; }
        public string RequestId { get; set; }
        public bool IsSuccess { get; set; }
        public DateTime RequestTime { get; set; }
        public DateTime ResponseTime { get; set; }
    }

    public class Content
    {
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string MerchantName { get; set; }
        public int AccountType { get; set; }
        public string BankVerificationNumber { get; set; }
        public int KycLevel { get; set; }
        public string Currency { get; set; }
        public string SessionId { get; set; }
        public string EmailAddress { get; set; }
        public string CollectionAccount { get; set; }
        public string TransactionLimit { get; set; }
    }
}