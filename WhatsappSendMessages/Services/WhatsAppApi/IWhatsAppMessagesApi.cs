using System.Text.Json.Nodes;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Response;

namespace WhatsappSendMessages.Services.WhatsAppApi
{
    /// <summary>
    /// POST directo a {version}/{phone-number-id}/messages del Graph API. Se usa para
    /// payloads que la libreria WhatsappBusiness.CloudApi no puede modelar (p. ej.
    /// plantillas con variables de texto + boton de Flow).
    /// </summary>
    public interface IWhatsAppMessagesApi
    {
        Task<WhatsAppResponse> SendAsync(JsonObject payload, WhatsAppBusinessCloudApiConfig config, CancellationToken cancellationToken);
    }
}
