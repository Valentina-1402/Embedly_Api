namespace VirtualAccountPortal.Core.Dtos.OneToken
{
    public class OneTokenResponse
    {
        public bool IsSuccessful { get; set; }
        public string? Message { get; set; }
        public Data? Data { get; set; }
    }

    public class Data
    {
        public string? Token { get; set; }
        public string? UserName { get; set; }
    }

    public class OneTokenRequest
    {
        public string? UserName { get; set; }
        public string? Token { get; set; }
    }

    public class OneTokenData
    {
        public string? Data { get; set; }
    }
}