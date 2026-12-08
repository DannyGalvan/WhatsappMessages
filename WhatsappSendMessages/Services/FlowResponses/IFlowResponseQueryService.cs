using WhatsappSendMessages.Entities.Response;

namespace WhatsappSendMessages.Services.FlowResponses
{
    public interface IFlowResponseQueryService
    {
        Task<PagedResponse<FlowResponseDto>> ListAsync(FlowResponseFilter filter, CancellationToken cancellationToken);

        Task<FlowResponseDto?> GetAsync(long id, CancellationToken cancellationToken);
    }
}
