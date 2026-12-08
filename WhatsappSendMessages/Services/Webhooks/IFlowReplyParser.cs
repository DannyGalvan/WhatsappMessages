namespace WhatsappSendMessages.Services.Webhooks
{
    /// <summary>
    /// Extrae del payload del webhook las respuestas de WhatsApp Flows
    /// (mensajes interactive de tipo nfm_reply). Cualquier otro evento se ignora.
    /// </summary>
    public interface IFlowReplyParser
    {
        /// <exception cref="System.Text.Json.JsonException">Si el body no es JSON valido.</exception>
        IReadOnlyList<FlowReply> Parse(byte[] body);
    }
}
