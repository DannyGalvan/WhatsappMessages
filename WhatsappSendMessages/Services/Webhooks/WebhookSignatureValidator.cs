using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using WhatsappSendMessages.Configurations.Options;

namespace WhatsappSendMessages.Services.Webhooks
{
    public class WebhookSignatureValidator(IOptions<WhatsAppWebhookOptions> options) : IWebhookSignatureValidator
    {
        private const string Prefix = "sha256=";

        public bool IsValid(byte[] body, string? signatureHeader)
        {
            var secret = options.Value.AppSecret;
            if (string.IsNullOrEmpty(secret))
                return true;

            if (signatureHeader is null || !signatureHeader.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
                return false;

            byte[] received;
            try
            {
                received = Convert.FromHexString(signatureHeader[Prefix.Length..]);
            }
            catch (FormatException)
            {
                return false;
            }

            var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), body);
            return CryptographicOperations.FixedTimeEquals(expected, received);
        }
    }
}
