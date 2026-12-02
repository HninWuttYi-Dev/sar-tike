namespace SarTike.Domain.Events.LetterEvent.Dtos;

/// <summary>
/// Domain notification published when a letter submission fails validation.
/// Uses nullable IDs because the letter was never created and sender/receiver might not exist.
/// </summary>
public record LetterRejectedEvent(
    string? LetterId,
    string? SenderId,
    string? ReceiverId,
    string? Title,
    string Reason,
    DateTime OccurredAtUtc) : INotification;
