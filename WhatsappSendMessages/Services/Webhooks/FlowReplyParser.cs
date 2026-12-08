using System.Text.Json;

namespace WhatsappSendMessages.Services.Webhooks
{
    public class FlowReplyParser : IFlowReplyParser
    {
        private const string FlowTokenField = "flow_token";

        public IReadOnlyList<FlowReply> Parse(byte[] body)
        {
            using var document = JsonDocument.Parse(body);
            var replies = new List<FlowReply>();

            foreach (var value in EnumerateValues(document.RootElement))
            {
                var contactNames = ContactNamesByWaId(value);

                foreach (var message in EnumerateArray(value, "messages"))
                {
                    if (TryParseFlowReply(message, contactNames, out var reply))
                        replies.Add(reply);
                }
            }

            return replies;
        }

        // entry[].changes[].value
        private static IEnumerable<JsonElement> EnumerateValues(JsonElement root) =>
            EnumerateArray(root, "entry")
                .SelectMany(entry => EnumerateArray(entry, "changes"))
                .Where(change => change.TryGetProperty("value", out _))
                .Select(change => change.GetProperty("value"));

        private static Dictionary<string, string> ContactNamesByWaId(JsonElement value) =>
            EnumerateArray(value, "contacts")
                .Select(c => (WaId: GetString(c, "wa_id"), Name: c.TryGetProperty("profile", out var p) ? GetString(p, "name") : null))
                .Where(c => c.WaId is not null && c.Name is not null)
                .GroupBy(c => c.WaId!)
                .ToDictionary(g => g.Key, g => g.First().Name!);

        private static bool TryParseFlowReply(JsonElement message, Dictionary<string, string> contactNames, out FlowReply reply)
        {
            reply = null!;

            if (GetString(message, "type") != "interactive"
                || !message.TryGetProperty("interactive", out var interactive)
                || GetString(interactive, "type") != "nfm_reply"
                || !interactive.TryGetProperty("nfm_reply", out var nfmReply))
                return false;

            var messageId = GetString(message, "id");
            var waId = GetString(message, "from");
            var responseJson = GetString(nfmReply, "response_json");
            if (messageId is null || waId is null || responseJson is null)
                return false;

            var contextMessageId = message.TryGetProperty("context", out var context)
                ? GetString(context, "id") ?? string.Empty
                : string.Empty;

            var answers = ParseAnswers(responseJson, out var flowToken);

            reply = new FlowReply(
                messageId,
                contextMessageId,
                waId,
                contactNames.GetValueOrDefault(waId),
                ParseTimestamp(GetString(message, "timestamp")),
                flowToken,
                responseJson,
                answers);
            return true;
        }

        // response_json viene como string con el JSON del formulario: {"flow_token": "...", "campo": valor, ...}
        private static Dictionary<string, string> ParseAnswers(string responseJson, out string? flowToken)
        {
            flowToken = null;
            var answers = new Dictionary<string, string>();

            using var document = JsonDocument.Parse(responseJson);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                return answers;

            foreach (var property in document.RootElement.EnumerateObject())
            {
                var value = property.Value.ValueKind == JsonValueKind.String
                    ? property.Value.GetString()!
                    : property.Value.GetRawText();

                if (property.Name == FlowTokenField)
                    flowToken = value;
                else
                    answers[property.Name] = value;
            }

            return answers;
        }

        private static DateTime ParseTimestamp(string? unixSeconds) =>
            long.TryParse(unixSeconds, out var seconds)
                ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime
                : DateTime.UtcNow;

        private static IEnumerable<JsonElement> EnumerateArray(JsonElement element, string property) =>
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(property, out var array)
            && array.ValueKind == JsonValueKind.Array
                ? array.EnumerateArray()
                : [];

        private static string? GetString(JsonElement element, string property) =>
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(property, out var value)
            && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
    }
}
