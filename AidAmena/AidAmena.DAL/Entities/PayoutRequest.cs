using System.ComponentModel.DataAnnotations;

namespace AidAmena.DAL.Entities;

public sealed class PayoutRequest
{
    public int Id { get; set; }
    public string ArtisanId { get; set; } = string.Empty;
    public Artisan Artisan { get; set; } = null!;
    public decimal Amount { get; set; }
    [MaxLength(40)] public string Method { get; set; } = string.Empty;
    [MaxLength(300)] public string AccountDetails { get; set; } = string.Empty;
    [MaxLength(30)] public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    [MaxLength(500)] public string? AdminNote { get; set; }
}
