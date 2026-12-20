namespace CongChua.Services.Chat
{
    public class ChatBotReplyResult
    {
        public string Reply { get; set; } = string.Empty;
        public bool ShouldEscalateToManager { get; set; }
        public string? EscalationReason { get; set; }
        public string Source { get; set; } = "LocalAI";
    }

    public interface IChatBotService
    {
        Task<ChatBotReplyResult> GenerateReplyAsync(
            string customerMessage,
            IReadOnlyList<(string Role, string Content)> recentHistory,
            CancellationToken ct = default);
    }
}
