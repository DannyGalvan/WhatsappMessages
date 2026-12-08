namespace WhatsappSendMessages.Services.Webhooks
{
    /// <summary>Respuesta de un Flow extraida del payload del webhook.</summary>
    public sealed record FlowReply(
        string MessageId,
        string ContextMessageId,
        string WaId,
        string? ContactName,
        DateTime ReceivedAt,
        string? FlowToken,
        string ResponseJson,
        IReadOnlyDictionary<string, string> Answers);
}
