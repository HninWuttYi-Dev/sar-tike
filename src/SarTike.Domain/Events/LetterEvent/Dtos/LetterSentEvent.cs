namespace SarTike.Domain.Events.LetterEvent.Dtos;

/// <summary>
/// Domain notification published when the post office accepts a valid letter.
/// Carries plain facts only (IDs, title, flags, UTC timestamp) — no EF entities or services.
/// </summary>
public record LetterSentEvent(
    string LetterId,
    string SenderId,
    string ReceiverId,
    string Title,
    bool NotifyReceiver,
    DateTime OccurredAtUtc) : INotification;
