using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Response;

namespace WhatsappSendMessages.Services.WhatsAppApi
{
    public class WhatsAppMessagesApi(HttpClient httpClient) : IWhatsAppMessagesApi
    {
        public static readonly Uri GraphApiBaseAddress = new("https://graph.facebook.com/");

        public async Task<WhatsAppResponse> SendAsync(JsonObject payload, WhatsAppBusinessCloudApiConfig config, CancellationToken cancellationToken)
        {
            var path = $"{config.Version}/{config.WhatsAppBusinessPhoneNumberId}/messages";

            using var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", config.AccessToken);

            using var response = await httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new WhatsAppApiException(ExtractErrorMessage(body, (int)response.StatusCode), (int)response.StatusCode, body);

            return JsonSerializer.Deserialize<WhatsAppResponse>(body)
                ?? throw new WhatsAppApiException("Respuesta vacia del API de WhatsApp", (int)response.StatusCode, body);
        }

        private static string ExtractErrorMessage(string body, int statusCode)
        {
            try
            {
                var message = JsonNode.Parse(body)?["error"]?["message"]?.GetValue<string>();
                if (!string.IsNullOrWhiteSpace(message))
                    return message;
            }
            catch (JsonException)
            {
                // Cuerpo no JSON (p. ej. HTML de un proxy): se usa el mensaje generico.
            }

            return $"El API de WhatsApp respondio {statusCode}";
        }
    }
}
