using System.Text.Json.Nodes;
using WhatsappSendMessages.Entities.Request;
using WhatsappSendMessages.Services.Templates;

namespace WhatsappSendMessages.Tests.Unit;

public class FlowTemplatePayloadFactoryTests
{
    private readonly FlowTemplatePayloadFactory _sut = new(new TextTemplateMessageRequestFactory());

    [Fact]
    public void AgregaBotonFlowDespuesDeHeaderYBody()
    {
        var req = new TemplateRequest
        {
            Number = "5215512345678",
            TemplateName = "asistencia_proyectos",
            FlowToken = "token-1",
            Parameters = new List<TemplateParameter>
            {
                new() { Component = "header", Type = "text", ParameterName = "proyecto", Text = "CEMPRO" },
                new() { Type = "text", ParameterName = "nombre_persona", Text = "Juan" }
            }
        };

        var payload = _sut.Create(req);

        var expected = JsonNode.Parse("""
            {
              "messaging_product": "whatsapp",
              "recipient_type": "individual",
              "to": "5215512345678",
              "type": "template",
              "template": {
                "name": "asistencia_proyectos",
                "language": { "code": "es_MX" },
                "components": [
                  { "type": "header", "parameters": [ { "type": "text", "parameter_name": "proyecto", "text": "CEMPRO" } ] },
                  { "type": "body", "parameters": [ { "type": "text", "parameter_name": "nombre_persona", "text": "Juan" } ] },
                  {
                    "type": "button", "sub_type": "flow", "index": "0",
                    "parameters": [ { "type": "action", "action": { "flow_token": "token-1" } } ]
                  }
                ]
              }
            }
            """)!;

        Assert.True(JsonNode.DeepEquals(expected, payload),
            $"Payload no coincide.\\nEsperado: {expected.ToJsonString()}\\nActual:   {payload.ToJsonString()}");
    }

    [Fact]
    public void SinParametros_CreaComponentesSoloConBoton()
    {
        var req = new TemplateRequest { Number = "1", TemplateName = "t", FlowToken = "tk" };

        var components = _sut.Create(req)["template"]!["components"]!.AsArray();

        var button = Assert.Single(components)!;
        Assert.Equal("button", button["type"]!.GetValue<string>());
    }
}
