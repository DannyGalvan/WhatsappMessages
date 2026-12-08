using Microsoft.EntityFrameworkCore;
using WhatsappSendMessages.Context;
using WhatsappSendMessages.Entities;

namespace WhatsappSendMessages.Services.Webhooks
{
    public class FlowResponseRecorder(WhatsappMessagesContext context) : IFlowResponseRecorder
    {
        public async Task<int> RecordAsync(IReadOnlyList<FlowReply> replies, CancellationToken cancellationToken)
        {
            if (replies.Count == 0)
                return 0;

            var messageIds = replies.Select(r => r.MessageId).ToList();
            var existing = await context.FlowResponses
                .Where(f => messageIds.Contains(f.MessageId))
                .Select(f => f.MessageId)
                .ToListAsync(cancellationToken);

            var newReplies = replies
                .Where(r => !existing.Contains(r.MessageId))
                .DistinctBy(r => r.MessageId)
                .ToList();
            if (newReplies.Count == 0)
                return 0;

            var contextIds = newReplies.Select(r => r.ContextMessageId).Distinct().ToList();
            // MessagesTemplate.MessageId no es unico en BD: si hubiera duplicados se toma el primero.
            var templateIds = (await context.MessagesTemplate
                    .Where(m => contextIds.Contains(m.MessageId))
                    .Select(m => new { m.MessageId, m.Id })
                    .ToListAsync(cancellationToken))
                .DistinctBy(m => m.MessageId)
                .ToDictionary(m => m.MessageId, m => m.Id);

            context.FlowResponses.AddRange(newReplies.Select(r => new FlowResponse
            {
                MessageId = r.MessageId,
                ContextMessageId = r.ContextMessageId,
                MessagesTemplateId = templateIds.TryGetValue(r.ContextMessageId, out var id) ? id : null,
                FlowToken = r.FlowToken,
                WaId = r.WaId,
                ContactName = r.ContactName,
                ResponseJson = r.ResponseJson,
                ReceivedAt = r.ReceivedAt,
                Answers = r.Answers
                    .Select(a => new FlowResponseAnswer { FieldName = a.Key, Value = a.Value })
                    .ToList()
            }));

            await context.SaveChangesAsync(cancellationToken);
            return newReplies.Count;
        }
    }
}
