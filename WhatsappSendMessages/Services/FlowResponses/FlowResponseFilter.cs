namespace WhatsappSendMessages.Services.FlowResponses
{
    /// <summary>Filtros de GET api/v1/FlowResponses. Todos opcionales; fechas sobre ReceivedAt (UTC).</summary>
    public class FlowResponseFilter
    {
        public const int MaxPageSize = 200;

        public string? TemplateName { get; set; }
        public string? WaId { get; set; }
        public string? FlowToken { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
