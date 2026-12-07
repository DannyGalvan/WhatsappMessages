using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Response;
using WhatsappSendMessages.Entities.Request;
using WhatsappSendMessages.Services.WhatsAppApi;

namespace WhatsappSendMessages.Services.Templates
{
    public class TemplateMessageSender(
        ITextTemplateMessageRequestFactory factory,
        IFlowTemplatePayloadFactory flowFactory,
        IWhatsAppBusinessClient client,
        IWhatsAppMessagesApi messagesApi,
        IWhatsAppCloudApiConfigProvider configProvider,
        ISentMessageRecorder recorder) : ITemplateMessageSender
    {
        public async Task<WhatsAppResponse> SendAsync(TemplateRequest request, CancellationToken cancellationToken)
        {
            var cloudApiConfig = await configProvider.GetCurrentConfigAsync(cancellationToken);

            // Con flowToken se agrega el componente button/flow, que la libreria no
            // soporta junto con variables de texto: se manda por el cliente propio.
            var response = string.IsNullOrWhiteSpace(request.FlowToken)
                ? await client.SendTextMessageTemplateAsync(factory.Create(request), cloudApiConfig, cancellationToken)
                : await messagesApi.SendAsync(flowFactory.Create(request), cloudApiConfig, cancellationToken);

            await recorder.RecordAsync(response, request.TemplateName, cancellationToken);

            return response;
        }
    }
}
