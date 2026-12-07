using WhatsappSendMessages.Services.FlowResponses;
using WhatsappSendMessages.Services.Webhooks;

namespace WhatsappSendMessages.Configurations.Extensions
{
    public static class FlowResponseServiceExtensions
    {
        // Webhook de Meta (firma + parser + recorder) y consulta de respuestas de Flows.
        public static IServiceCollection AddFlowResponseServices(this IServiceCollection services)
        {
            services.AddSingleton<IWebhookSignatureValidator, WebhookSignatureValidator>();
            services.AddSingleton<IFlowReplyParser, FlowReplyParser>();
            services.AddScoped<IFlowResponseRecorder, FlowResponseRecorder>();
            services.AddScoped<IFlowResponseQueryService, FlowResponseQueryService>();
            return services;
        }
    }
}
