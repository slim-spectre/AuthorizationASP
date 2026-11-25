using System.ComponentModel.DataAnnotations;

public class Note
{
    public Guid Id { get; set; }
    [Required]
    [Range(1, 100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [Range(1,200)]
    public string Content { get; set; } = string.Empty;
    public bool IsPinned { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}