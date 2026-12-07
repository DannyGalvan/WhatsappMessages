using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappSendMessages.Services.WhatsAppApi;

namespace WhatsappSendMessages.Tests.Unit;

public class WhatsAppMessagesApiTests
{
    private static readonly WhatsAppBusinessCloudApiConfig Config = new()
    {
        WhatsAppBusinessPhoneNumberId = "123",
        AccessToken = "tok",
        Version = "v22.0"
    };

    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            RequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }

    private static (WhatsAppMessagesApi Api, StubHandler Handler) Create(HttpStatusCode status, string body)
    {
        var handler = new StubHandler(status, body);
        var http = new HttpClient(handler) { BaseAddress = WhatsAppMessagesApi.GraphApiBaseAddress };
        return (new WhatsAppMessagesApi(http), handler);
    }

    [Fact]
    public async Task Exito_PosteaAlEndpointConBearer_YDeserializaRespuesta()
    {
        var (api, handler) = Create(HttpStatusCode.OK,
            """{"messaging_product":"whatsapp","contacts":[{"input":"1","wa_id":"2"}],"messages":[{"id":"wamid.x"}]}""");

        var result = await api.SendAsync(new JsonObject { ["to"] = "1" }, Config, CancellationToken.None);

        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
        Assert.Equal("https://graph.facebook.com/v22.0/123/messages", handler.Request.RequestUri!.ToString());
        Assert.Equal("Bearer", handler.Request.Headers.Authorization!.Scheme);
        Assert.Equal("tok", handler.Request.Headers.Authorization.Parameter);
        Assert.Equal("""{"to":"1"}""", handler.RequestBody);
        Assert.Equal("wamid.x", result.Messages[0].Id);
        Assert.Equal("2", result.Contacts[0].WaId);
    }

    [Fact]
    public async Task Error_LanzaExcepcionConMensajeDeMeta()
    {
        var (api, _) = Create(HttpStatusCode.BadRequest,
            """{"error":{"message":"(#132000) Number of parameters does not match the expected number of params","code":132000}}""");

        var ex = await Assert.ThrowsAsync<WhatsAppApiException>(
            () => api.SendAsync(new JsonObject(), Config, CancellationToken.None));

        Assert.Equal("(#132000) Number of parameters does not match the expected number of params", ex.Message);
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Error_SinJson_UsaMensajeGenerico()
    {
        var (api, _) = Create(HttpStatusCode.BadGateway, "<html>bad gateway</html>");

        var ex = await Assert.ThrowsAsync<WhatsAppApiException>(
            () => api.SendAsync(new JsonObject(), Config, CancellationToken.None));

        Assert.Equal("El API de WhatsApp respondio 502", ex.Message);
    }
}
