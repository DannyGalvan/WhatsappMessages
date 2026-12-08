using Lombok.NET;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text.Json;
using WhatsappSendMessages.Configurations.Options;
using WhatsappSendMessages.Services.Webhooks;

namespace WhatsappSendMessages.Controllers
{
    [AllArgsConstructor]
    [Route("api/v1/[controller]")]
    [ApiController]
    public partial class WebHookMessagesController : ControllerBase
    {
        private readonly ILogger<WebHookMessagesController> _logger;
        private readonly IOptions<WhatsAppWebhookOptions> _options;
        private readonly IWebhookSignatureValidator _signatureValidator;
        private readonly IFlowReplyParser _parser;
        private readonly IFlowResponseRecorder _recorder;

        [HttpGet]
        public ActionResult<string> ConfigureWhatsAppMessageWebhook([FromQuery(Name = "hub.mode")] string? hubMode,
            [FromQuery(Name = "hub.challenge")] string? hubChallenge,
            [FromQuery(Name = "hub.verify_token")] string? hubVerifyToken)
        {

            if (hubMode == "subscribe" && hubVerifyToken == _options.Value.VerifyToken)
            {
                _logger.LogInformation("El WebHook ha sido verificado con exito");
                return Ok(hubChallenge);
            }

            _logger.LogWarning("el token no es el correcto {token}", hubVerifyToken);

            return Unauthorized("forbiden");
        }

        /// <summary>
        /// Eventos de Meta. Guarda las respuestas de WhatsApp Flows; el resto de eventos
        /// (statuses, otros mensajes) se acepta con 200 sin procesar para que Meta no reintente.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReceiveWhatsAppEvents(CancellationToken cancellationToken)
        {
            // Se lee el body crudo: la firma se calcula sobre los bytes exactos que envia Meta.
            using var buffer = new MemoryStream();
            await Request.Body.CopyToAsync(buffer, cancellationToken);
            var body = buffer.ToArray();

            if (!_signatureValidator.IsValid(body, Request.Headers["X-Hub-Signature-256"]))
            {
                _logger.LogWarning("Evento del webhook rechazado: firma X-Hub-Signature-256 invalida");
                return Unauthorized();
            }

            IReadOnlyList<FlowReply> replies;
            try
            {
                replies = _parser.Parse(body);
            }
            catch (JsonException e)
            {
                _logger.LogWarning(e, "Evento del webhook con JSON invalido");
                return BadRequest();
            }

            var saved = await _recorder.RecordAsync(replies, cancellationToken);
            if (saved > 0)
                _logger.LogInformation("Se guardaron {cantidad} respuestas de Flow", saved);

            return Ok();
        }
    }
}
