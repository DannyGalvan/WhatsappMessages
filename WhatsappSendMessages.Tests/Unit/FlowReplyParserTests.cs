using System.Text;
using System.Text.Json;
using WhatsappSendMessages.Services.Webhooks;

namespace WhatsappSendMessages.Tests.Unit;

public class FlowReplyParserTests
{
    private readonly FlowReplyParser _sut = new();

    public static string FlowReplyPayload(string messageId, string contextId, string responseJson, string waId = "5215512345678") =>
        JsonSerializer.Serialize(new
        {
            @object = "whatsapp_business_account",
            entry = new[]
            {
                new
                {
                    id = "WABA",
                    changes = new[]
                    {
                        new
                        {
                            field = "messages",
                            value = new
                            {
                                messaging_product = "whatsapp",
                                contacts = new[] { new { profile = new { name = "Juan Mendez" }, wa_id = waId } },
                                messages = new[]
                                {
                                    new
                                    {
                                        context = new { from = "50200000000", id = contextId },
                                        from = waId,
                                        id = messageId,
                                        timestamp = "1765000000",
                                        type = "interactive",
                                        interactive = new
                                        {
                                            type = "nfm_reply",
                                            nfm_reply = new { response_json = responseJson, body = "Sent", name = "flow" }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        });

    private IReadOnlyList<FlowReply> Parse(string json) => _sut.Parse(Encoding.UTF8.GetBytes(json));

    [Fact]
    public void NfmReply_ExtraeRespuestaConCamposYFlowToken()
    {
        var json = FlowReplyPayload("wamid.reply", "wamid.template",
            """{"flow_token":"tk-1","asistira":"si","acompanantes":2,"dias":["lunes","martes"]}""");

        var reply = Assert.Single(Parse(json));

        Assert.Equal("wamid.reply", reply.MessageId);
        Assert.Equal("wamid.template", reply.ContextMessageId);
        Assert.Equal("5215512345678", reply.WaId);
        Assert.Equal("Juan Mendez", reply.ContactName);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1765000000).UtcDateTime, reply.ReceivedAt);
        Assert.Equal("tk-1", reply.FlowToken);
        Assert.Equal(3, reply.Answers.Count);
        Assert.Equal("si", reply.Answers["asistira"]);
        Assert.Equal("2", reply.Answers["acompanantes"]);
        Assert.Equal("""["lunes","martes"]""", reply.Answers["dias"]);
    }

    [Fact]
    public void EventoDeStatus_SeIgnora()
    {
        var json = """
            {"object":"whatsapp_business_account","entry":[{"id":"WABA","changes":[{"field":"messages",
              "value":{"messaging_product":"whatsapp","statuses":[{"id":"wamid.x","status":"delivered"}]}}]}]}
            """;

        Assert.Empty(Parse(json));
    }

    [Fact]
    public void MensajeDeTexto_SeIgnora()
    {
        var json = """
            {"entry":[{"changes":[{"value":{"messages":[{"from":"1","id":"wamid.t","timestamp":"1","type":"text","text":{"body":"hola"}}]}}]}]}
            """;

        Assert.Empty(Parse(json));
    }

    [Fact]
    public void JsonInvalido_LanzaJsonException()
    {
        Assert.ThrowsAny<JsonException>(() => Parse("no es json"));
    }
}
