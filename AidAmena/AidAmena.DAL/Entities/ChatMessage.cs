using System.ComponentModel.DataAnnotations;

namespace AidAmena.DAL.Entities;

public sealed class ChatMessage
{
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; } = null!;
    [Required] public string SenderUserId { get; set; } = string.Empty;
    public User Sender { get; set; } = null!;
    [Required, MaxLength(2000)] public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
