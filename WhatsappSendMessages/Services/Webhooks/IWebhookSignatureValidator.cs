namespace WhatsappSendMessages.Services.Webhooks
{
    /// <summary>Valida el header X-Hub-Signature-256 que Meta firma con el App Secret.</summary>
    public interface IWebhookSignatureValidator
    {
        bool IsValid(byte[] body, string? signatureHeader);
    }
}
