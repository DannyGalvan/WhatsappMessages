namespace WhatsappSendMessages.Entities.Request
{
    public class TemplateParameter
    {
        /// <summary>
        /// Componente de la plantilla al que pertenece la variable: "header" (Titulo)
        /// o "body" (Texto). Opcional; si se omite se asume "body".
        /// </summary>
        public string? Component { get; set; }
        public string Type { get; set; } = string.Empty;
        public string ParameterName { get; set; } = string.Empty;
        public string? Text { get; set; } = string.Empty;
    }
}
