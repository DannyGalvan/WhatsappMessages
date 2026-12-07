using System.Text.Json.Nodes;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Response;
using WhatsappSendMessages.Services.WhatsAppApi;

namespace WhatsappSendMessages.Tests.Infrastructure;

/// <summary>Fake de IWhatsAppMessagesApi: guarda el ultimo payload y devuelve una respuesta fija.</summary>
public class FakeWhatsAppMessagesApi : IWhatsAppMessagesApi
{
    public JsonObject? LastPayload { get; private set; }
    public int CallCount { get; private set; }

    public void Reset()
    {
        LastPayload = null;
        CallCount = 0;
    }

    public Task<WhatsAppResponse> SendAsync(JsonObject payload, WhatsAppBusinessCloudApiConfig config, CancellationToken cancellationToken)
    {
        CallCount++;
        LastPayload = payload;
        return Task.FromResult(new WhatsAppResponse
        {
            MessagingProduct = "whatsapp",
            Contacts = new List<Contact> { new() { Input = "5215512345678", WaId = "5215512345678" } },
            Messages = new List<Message> { new() { Id = "wamid.flow" } }
        });
    }
}
