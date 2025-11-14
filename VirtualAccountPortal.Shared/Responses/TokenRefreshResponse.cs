namespace VirtualAccountPortal.Shared.Responses
{
    public class TokenRefreshResponse : BaseApiResponse
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}