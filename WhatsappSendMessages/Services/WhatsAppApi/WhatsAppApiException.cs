namespace WhatsappSendMessages.Services.WhatsAppApi
{
    /// <summary>Error devuelto por el Graph API. El mensaje es el error.message de Meta
    /// (p. ej. "(#132000) Number of parameters does not match ...").</summary>
    public class WhatsAppApiException(string message, int statusCode, string responseBody) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
        public string ResponseBody { get; } = responseBody;
    }
}
