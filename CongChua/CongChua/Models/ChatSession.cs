using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public static class ChatSessionStatuses
    {
        public const string BotHandling = "BotHandling";
        public const string WaitingManager = "WaitingManager";
        public const string ManagerHandling = "ManagerHandling";
        public const string Closed = "Closed";
    }

    public class ChatSession
    {
        [Key]
        public int SessionId { get; set; }

        [Required, StringLength(64)]
        public string SessionToken { get; set; } = string.Empty;

        public int? UserId { get; set; }
        public User? User { get; set; }

        [Required, StringLength(120)]
        public string CustomerName { get; set; } = "Khách hàng";

        [StringLength(150)]
        public string? CustomerEmail { get; set; }

        [StringLength(30)]
        public string? CustomerPhone { get; set; }

        [Required, StringLength(30)]
        public string Status { get; set; } = ChatSessionStatuses.BotHandling;

        [StringLength(255)]
        public string? EscalationReason { get; set; }

        public int? AssignedManagerId { get; set; }
        public User? AssignedManager { get; set; }

        [StringLength(300)]
        public string? LastMessagePreview { get; set; }

        public int UnreadForManager { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? EscalatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
