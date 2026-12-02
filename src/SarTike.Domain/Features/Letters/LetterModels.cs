using SarTike.Domain.Events.LetterEvent.Dtos;

namespace SarTike.Domain.Features.Letters;

public record CreateLetterRequest(
    string SenderId,
    string ReceiverId,
    string Title,
    string Body,
    bool NotifyReceiver);

public record LetterResponse(
    string Id,
    string SenderId,
    string SenderName,
    string ReceiverId,
    string ReceiverName,
    string Title,
    string Body,
    string Status,
    bool NotifyReceiver,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DeliveredAt,
    LetterSentEvent? EventPayload = null);
