namespace VirtualAccountPortal.Shared.Services.OneToken
{
    public interface IOneTokenService
    {
        Task<bool> TokenLogin(OneTokenLoginDto oneTokenLoginDto);
    }
}