using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.VAccount;
using VirtualAccountPortal.Shared.Pagination;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ServiceResponse<PaginatedList<GetPendingRequestDto>>> GetPendingRequestAsync(BaseQueryModel model);

        Task<ServiceResponse<PaginatedList<GetApprovedRequestDto>>> GetApprovedRequestAsync(BaseQueryModel model, string username);

        Task<ServiceResponse<PaginatedList<GetReturnedRequestDto>>> GetReturnedRequestAsync(BaseQueryModel model, string username);

        Task<ServiceResponse<PaginatedList<GetPendingRequestDto>>> GetPendingRequestApproverAsync(BaseQueryModel model);

        Task<ServiceResponse<PaginatedList<GetApprovedApproverRequestDto>>> GetApprovedApproverRequestAsync(BaseQueryModel model, string username);

        Task<ServiceResponse<PaginatedList<GetReturnedRequestDto>>> GetReturnedRequestApproverAsync(BaseQueryModel model, string username);

        Task<ServiceResponse<PaginatedList<AllPartnersDto>>> GetAllPartnerAsync(BaseQueryModel model);

        Task<ServiceResponse<PaginatedList<InitiatorApproverDto>>> GetAuditLogForInitiatorAndApprover(QueryModel model);

        Task<ServiceResponse<GetPartnerDetailsDto>> GetPartnerDetails(Guid acccountId);

        Task<ServiceResponse<AdminDashboardResponse>> GetAdminSummary();

        Task<ServiceResponse<PaginatedList<GetAllAccountGeneratedResponse>>> GetAccountGeneratedByAccountId(QueryModel model, Guid accountId);

        Task<ServiceResponse<GetInflowsByMonth>> GetInflowByMonths();

        Task<ServiceResponse<List<GetTopCustomerDto>>> AdminCardSummary(Query request);
    }
}