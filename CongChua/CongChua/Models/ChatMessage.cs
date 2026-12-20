using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public static class ChatSenderRoles
    {
        public const string Customer = "Customer";
        public const string Bot = "Bot";
        public const string Manager = "Manager";
        public const string System = "System";
    }

    public class ChatMessage
    {
        [Key]
        public int MessageId { get; set; }

        public int SessionId { get; set; }
        public ChatSession? Session { get; set; }

        [Required, StringLength(20)]
        public string SenderRole { get; set; } = ChatSenderRoles.Customer;

        [Required, StringLength(120)]
        public string SenderName { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public bool IsEscalationTrigger { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
