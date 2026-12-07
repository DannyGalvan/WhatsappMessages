namespace WhatsappSendMessages.Entities.Request
{
    public class TemplateRequest
    {
        public string Number { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public List<TemplateParameter>? Parameters { get; set; }

        /// <summary>
        /// Opcional. Solo para plantillas con boton de Flow ("Completar proceso"):
        /// token que Meta devuelve en el webhook cuando el usuario completa el flujo,
        /// util para correlacionar la respuesta con este envio.
        /// </summary>
        public string? FlowToken { get; set; }
    }
}
