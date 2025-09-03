using System.ComponentModel.DataAnnotations;

namespace Chat.Core.Domain;

public class Message
{
    [Key]
    public long Id { get; set; }
    [Required, MaxLength(64)]
    public string AuthorDisplay { get; set; } = default!;
    [Required, MaxLength(2048)]
    public string Text { get; set; } = default!;
    public DateTimeOffset TimestampUtc { get; set; }
}
