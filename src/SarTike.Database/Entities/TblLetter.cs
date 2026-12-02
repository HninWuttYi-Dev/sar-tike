namespace SarTike.Database.Entities;

public class TblLetter
{
    public string Id { get; set; } = string.Empty;
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public LetterStatus Status { get; set; }
    public bool NotifyReceiver { get; set; }

    // WHY DateTime (UTC) instead of DateTimeOffset: EF Core's SQLite provider
    // cannot translate ORDER BY on DateTimeOffset columns.
    public DateTime CreatedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
}
