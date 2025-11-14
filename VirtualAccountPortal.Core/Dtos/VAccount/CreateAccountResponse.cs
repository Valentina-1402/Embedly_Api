namespace VirtualAccountPortal.Core.Dtos.VAccount
{
    public class CreateAccountResponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public Data data { get; set; }
    }

    public class Data
    {
        public string id { get; set; }
        public string accountName { get; set; }
        public string accountNumber { get; set; }
        public string accountPrefix { get; set; }
        public DateTime dateCreated { get; set; }
    }

    public class CreateAccountRequest
    {
        public string accountName { get; set; }
        public string accountPrefix { get; set; }
        public string CollectionAccountNo { get; set; }
    }

    public class GetAccountByPrefixresponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public Datum[] data { get; set; }
    }

    public class Datum
    {
        public string accountName { get; set; }
        public string accountPrefix { get; set; }
        public string accountNumber { get; set; }
        public object userId { get; set; }
        public object dateCreated { get; set; }
        public object dateUpdated { get; set; }
        public object dateDeleted { get; set; }
        public string id { get; set; }
    }

    public class GetTransactionByAccountNumberResponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public Data2 data { get; set; }
    }

    public class Data2
    {
        public Transaction[] transactions { get; set; }
        public int totalRecords { get; set; }
    }

    public class GetTransactionsByDate
    {
        public string message { get; set; }
        public int code { get; set; }
        public Data3 data { get; set; }
    }

    public class Data3
    {
        public Transaction[] transactions { get; set; }
        public int totalRecords { get; set; }
    }

    public class Transaction
    {
        public DateTime transactionDate { get; set; }
        public DateTime valueDate { get; set; }
        public float debitAmount { get; set; }
        public decimal creditAmount { get; set; }
        public string virtualAccountNumber { get; set; }
        public string collectionAccountNo { get; set; }
        public string narration { get; set; }
        public string userId { get; set; }
        public string originatorAccountName { get; set; }
        public string originatorAccountNumber { get; set; }
        public string originatorBankVerificationNumber { get; set; }
        public string senderBankName { get; set; }
        public string senderBankCode { get; set; }
        public string beneficiaryAccountName { get; set; }
        public string beneficiaryAccountNumber { get; set; }
        public string beneficiaryBankVerificationNumber { get; set; }
        public string originatorKYCLevel { get; set; }
        public string beneficiaryKYCLevel { get; set; }
        public string transactionType { get; set; }
        public string beneficiaryBankName { get; set; }
        public string transactionReference { get; set; }
        public string sessionID { get; set; }
        public string transactionId { get; set; }
        public string id { get; set; }
        public object dateCreated { get; set; }
        public object dateUpdated { get; set; }
        public object dateDeleted { get; set; }
    }

    public class GetTransactionByAccountNumber
    {
        public string AccountNumber { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;
    }

    public class GetTransactionsByDateRequest
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;
    }

    public class CreateMultipleAccountResponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public Datum[] data { get; set; }
    }

    public class UsersCountDto
    {
        public string message { get; set; }
        public int code { get; set; }
        public UserData data { get; set; }
    }

    public class UserData
    {
        public int usersCount { get; set; }
    }

    public class GetAllInflows
    {
        public string message { get; set; }
        public int code { get; set; }
        public DataInflow data { get; set; }
    }

    public class DataInflow
    {
        public decimal totalInflows { get; set; }
    }

    public class GetInflowsByMonth
    {
        public string message { get; set; }
        public int code { get; set; }
        public GetInflowsByMonthDatum[] data { get; set; }
    }

    public class GetInflowsByMonthDatum
    {
        public string month { get; set; }
        public decimal inflow { get; set; }
    }

    public class GetAllAccountsCount
    {
        public string message { get; set; }
        public int code { get; set; }
        public DataAccountCount data { get; set; }
    }

    public class DataAccountCount
    {
        public int accountsCount { get; set; }
    }

    public class GetTransactionById
    {
        public string message { get; set; }
        public int code { get; set; }
        public Transaction data { get; set; }
    }

    public class Data4
    {
        public Transaction transaction { get; set; }
    }

    public class GetCunulativeInflowByAccountNumberDto
    {
        public string message { get; set; }
        public int code { get; set; }
        public Data5 data { get; set; }
    }

    public class Data5
    {
        public Groupinflow[] groupInflows { get; set; }
    }

    public class Groupinflow
    {
        public string accountNumber { get; set; }
        public float totalAmount { get; set; }
    }

    public class GetInflowByAccountNumberRequest
    {
        public string AccountNumber { get; set; }
    }
}