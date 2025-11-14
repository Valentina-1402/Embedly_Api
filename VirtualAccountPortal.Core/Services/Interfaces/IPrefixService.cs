namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IPrefixService
    {
        Task<ServiceResponse<string>> CreatePrefix(Guid accountUserId, string username);
    }
}