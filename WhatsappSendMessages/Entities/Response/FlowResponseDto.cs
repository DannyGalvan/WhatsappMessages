namespace WhatsappSendMessages.Entities.Response
{
    public class FlowResponseDto
    {
        public long Id { get; set; }
        public string MessageId { get; set; } = string.Empty;
        public string ContextMessageId { get; set; } = string.Empty;
        public string? TemplateName { get; set; }
        public string? FlowToken { get; set; }
        public string WaId { get; set; } = string.Empty;
        public string? ContactName { get; set; }
        public DateTime ReceivedAt { get; set; }
        public Dictionary<string, string> Answers { get; set; } = [];
    }
}
