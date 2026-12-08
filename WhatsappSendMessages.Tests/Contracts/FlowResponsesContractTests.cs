using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using WhatsappBusiness.CloudApi.Response;
using WhatsappSendMessages.Tests.Infrastructure;
using WhatsappSendMessages.Tests.Unit;

namespace WhatsappSendMessages.Tests.Contracts;

/// <summary>
/// Flujo completo: envio de plantilla -> POST del webhook con la respuesta del Flow ->
/// consulta por GET api/v1/FlowResponses.
/// </summary>
public class FlowResponsesContractTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public FlowResponsesContractTests(CustomWebApplicationFactory factory) => _factory = factory;

    private async Task<HttpClient> CreateClientAsync()
    {
        var seed = await _factory.EnsureSeededAsync();
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-API-KEY", seed.NormalKey);
        return client;
    }

    private static Task<HttpResponseMessage> PostWebhookAsync(HttpClient client, string json) =>
        client.PostAsync("/api/v1/WebHookMessages", new StringContent(json, Encoding.UTF8, "application/json"));

    private async Task SendTemplateAsync(HttpClient client, string templateMessageId)
    {
        _factory.Fake.NextResponse = new WhatsAppResponse
        {
            MessagingProduct = "whatsapp",
            Contacts = new List<Contact> { new() { Input = "5215512345678", WaId = "5215512345678" } },
            Messages = new List<Message> { new() { Id = templateMessageId } }
        };
        var response = await client.PostAsJsonAsync("/api/v1/SendTemplateMessage",
            new { number = "5215512345678", templateName = "asistencia_proyectos" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task RespuestaDeFlow_SeGuarda_YSeConsultaLigadaALaPlantilla()
    {
        var client = await CreateClientAsync();
        var templateId = $"wamid.tpl-{Guid.NewGuid():N}";
        var token = $"tk-{Guid.NewGuid():N}";
        await SendTemplateAsync(client, templateId);

        var webhook = await PostWebhookAsync(client, FlowReplyParserTests.FlowReplyPayload(
            $"wamid.reply-{Guid.NewGuid():N}", templateId, $$"""{"flow_token":"{{token}}","asistira":"si"}"""));
        Assert.Equal(HttpStatusCode.OK, webhook.StatusCode);

        var list = await client.GetFromJsonAsync<JsonNode>($"/api/v1/FlowResponses?flowToken={token}");
        Assert.True(list!["success"]!.GetValue<bool>());
        Assert.Equal(1, list["data"]!["totalCount"]!.GetValue<int>());
        var item = list["data"]!["items"]![0]!;
        Assert.Equal("asistencia_proyectos", item["templateName"]!.GetValue<string>());
        Assert.Equal(templateId, item["contextMessageId"]!.GetValue<string>());
        Assert.Equal("Juan Mendez", item["contactName"]!.GetValue<string>());
        Assert.Equal("si", item["answers"]!["asistira"]!.GetValue<string>());

        var id = item["id"]!.GetValue<long>();
        var single = await client.GetFromJsonAsync<JsonNode>($"/api/v1/FlowResponses/{id}");
        Assert.Equal(token, single!["data"]!["flowToken"]!.GetValue<string>());
    }

    [Fact]
    public async Task EventoRepetido_NoSeDuplica()
    {
        var client = await CreateClientAsync();
        var token = $"tk-{Guid.NewGuid():N}";
        var payload = FlowReplyParserTests.FlowReplyPayload(
            $"wamid.reply-{Guid.NewGuid():N}", "wamid.sin-plantilla", $$"""{"flow_token":"{{token}}","x":"1"}""");

        Assert.Equal(HttpStatusCode.OK, (await PostWebhookAsync(client, payload)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PostWebhookAsync(client, payload)).StatusCode);

        var list = await client.GetFromJsonAsync<JsonNode>($"/api/v1/FlowResponses?flowToken={token}");
        Assert.Equal(1, list!["data"]!["totalCount"]!.GetValue<int>());
        Assert.Null(list["data"]!["items"]![0]!["templateName"]);
    }

    [Fact]
    public async Task EventoQueNoEsFlow_Retorna200()
    {
        var client = _factory.CreateClient();
        await _factory.EnsureSeededAsync();

        var response = await PostWebhookAsync(client,
            """{"object":"whatsapp_business_account","entry":[{"changes":[{"value":{"statuses":[{"id":"wamid.x","status":"read"}]}}]}]}""");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task JsonInvalido_Retorna400()
    {
        await _factory.EnsureSeededAsync();
        var response = await PostWebhookAsync(_factory.CreateClient(), "no es json");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConsultaSinApiKey_Retorna401()
    {
        await _factory.EnsureSeededAsync();
        var response = await _factory.CreateClient().GetAsync("/api/v1/FlowResponses");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IdInexistente_Retorna404()
    {
        var client = await CreateClientAsync();
        var response = await client.GetAsync("/api/v1/FlowResponses/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
