using System.ComponentModel.DataAnnotations;

namespace AidAmena.DAL.Entities;

public sealed class Favorite
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    [Required] public string ArtisanId { get; set; } = string.Empty;
    public Artisan Artisan { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
