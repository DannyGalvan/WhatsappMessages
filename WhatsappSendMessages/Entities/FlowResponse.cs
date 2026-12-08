using WhatsappSendMessages.Entities.Auditing;

namespace WhatsappSendMessages.Entities
{
    /// <summary>
    /// Respuesta de un usuario a un formulario de WhatsApp Flow, recibida por el webhook.
    /// Se liga al envio original (MessagesTemplate) por el wamid de la plantilla.
    /// </summary>
    public class FlowResponse : IAuditable
    {
        public long Id { get; set; }

        /// <summary>wamid del mensaje de respuesta. Unico: Meta puede reenviar el mismo evento.</summary>
        public string MessageId { get; set; } = string.Empty;

        /// <summary>wamid de la plantilla a la que responde el usuario (context.id).</summary>
        public string ContextMessageId { get; set; } = string.Empty;

        public long? MessagesTemplateId { get; set; }
        public MessagesTemplate? MessagesTemplate { get; set; }

        public string? FlowToken { get; set; }
        public string WaId { get; set; } = string.Empty;
        public string? ContactName { get; set; }

        /// <summary>response_json tal como lo envia Meta, para no perder nada.</summary>
        public string ResponseJson { get; set; } = string.Empty;

        public DateTime ReceivedAt { get; set; }

        public List<FlowResponseAnswer> Answers { get; set; } = [];

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
