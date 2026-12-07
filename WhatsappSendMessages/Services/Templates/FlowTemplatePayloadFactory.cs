using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using WhatsappSendMessages.Entities.Request;

namespace WhatsappSendMessages.Services.Templates
{
    public class FlowTemplatePayloadFactory(ITextTemplateMessageRequestFactory textFactory) : IFlowTemplatePayloadFactory
    {
        // El boton de Flow es el primero (y unico) de la plantilla.
        private const string FlowButtonIndex = "0";

        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public JsonObject Create(TemplateRequest request)
        {
            var textRequest = textFactory.Create(request);
            var payload = JsonSerializer.SerializeToNode(textRequest, SerializerOptions)!.AsObject();

            var template = payload["template"]!.AsObject();
            if (template["components"] is not JsonArray components)
            {
                components = new JsonArray();
                template["components"] = components;
            }

            components.Add(new JsonObject
            {
                ["type"] = "button",
                ["sub_type"] = "flow",
                ["index"] = FlowButtonIndex,
                ["parameters"] = new JsonArray
                {
                    new JsonObject
                    {
                        ["type"] = "action",
                        ["action"] = new JsonObject
                        {
                            ["flow_token"] = request.FlowToken
                        }
                    }
                }
            });

            return payload;
        }
    }
}
