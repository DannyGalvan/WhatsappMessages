using Microsoft.EntityFrameworkCore;
using WhatsappSendMessages.Context;
using WhatsappSendMessages.Entities;
using WhatsappSendMessages.Entities.Response;

namespace WhatsappSendMessages.Services.FlowResponses
{
    public class FlowResponseQueryService(WhatsappMessagesContext context) : IFlowResponseQueryService
    {
        public async Task<PagedResponse<FlowResponseDto>> ListAsync(FlowResponseFilter filter, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, FlowResponseFilter.MaxPageSize);

            var query = ApplyFilter(Query(), filter);

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(f => f.ReceivedAt)
                .ThenByDescending(f => f.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResponse<FlowResponseDto>
            {
                Items = items.Select(ToDto).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<FlowResponseDto?> GetAsync(long id, CancellationToken cancellationToken)
        {
            var entity = await Query().FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
            return entity is null ? null : ToDto(entity);
        }

        private IQueryable<FlowResponse> Query() =>
            context.FlowResponses
                .AsNoTracking()
                .Include(f => f.MessagesTemplate)
                .Include(f => f.Answers);

        private static IQueryable<FlowResponse> ApplyFilter(IQueryable<FlowResponse> query, FlowResponseFilter filter)
        {
            if (!string.IsNullOrWhiteSpace(filter.TemplateName))
                query = query.Where(f => f.MessagesTemplate != null && f.MessagesTemplate.MessageTemplateName == filter.TemplateName);
            if (!string.IsNullOrWhiteSpace(filter.WaId))
                query = query.Where(f => f.WaId == filter.WaId);
            if (!string.IsNullOrWhiteSpace(filter.FlowToken))
                query = query.Where(f => f.FlowToken == filter.FlowToken);
            if (filter.From is not null)
                query = query.Where(f => f.ReceivedAt >= filter.From);
            if (filter.To is not null)
                query = query.Where(f => f.ReceivedAt <= filter.To);
            return query;
        }

        private static FlowResponseDto ToDto(FlowResponse entity) => new()
        {
            Id = entity.Id,
            MessageId = entity.MessageId,
            ContextMessageId = entity.ContextMessageId,
            TemplateName = entity.MessagesTemplate?.MessageTemplateName,
            FlowToken = entity.FlowToken,
            WaId = entity.WaId,
            ContactName = entity.ContactName,
            ReceivedAt = entity.ReceivedAt,
            Answers = entity.Answers.ToDictionary(a => a.FieldName, a => a.Value)
        };
    }
}
