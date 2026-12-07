namespace WhatsappSendMessages.Entities
{
    /// <summary>Un campo del formulario respondido. Valores no texto se guardan como JSON.</summary>
    public class FlowResponseAnswer
    {
        public long Id { get; set; }
        public long FlowResponseId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
