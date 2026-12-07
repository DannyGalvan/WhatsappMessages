namespace WhatsappSendMessages.Services.Webhooks
{
    /// <summary>
    /// Persiste respuestas de Flows. Idempotente por MessageId: Meta puede
    /// reenviar el mismo evento y no debe duplicarse.
    /// </summary>
    public interface IFlowResponseRecorder
    {
        /// <returns>Cantidad de respuestas nuevas guardadas.</returns>
        Task<int> RecordAsync(IReadOnlyList<FlowReply> replies, CancellationToken cancellationToken);
    }
}
