using System.Text.Json.Nodes;
using WhatsappSendMessages.Entities.Request;

namespace WhatsappSendMessages.Services.Templates
{
    /// <summary>
    /// Arma el JSON de una plantilla con boton de Flow. La libreria de Meta no tiene
    /// un tipo que combine variables de texto (header/body) con el parametro "action"
    /// del boton, asi que se parte del request de texto y se agrega el componente
    /// button con sub_type "flow".
    /// </summary>
    public interface IFlowTemplatePayloadFactory
    {
        JsonObject Create(TemplateRequest request);
    }
}
