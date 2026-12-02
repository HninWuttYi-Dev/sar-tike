using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Features.AuditLog;

namespace SarTike.Domain.Events.LetterEvent.Tasks;

/// <summary>
/// Delivery department: moves the letter into the receiver's mailbox (Delivered) and logs it.
/// Unit-of-work rule: stages changes on the shared AppDbContext and NEVER calls SaveChangesAsync.
/// </summary>
public class LetterDeliveryHandler(
    IAuditService auditService,
    IPostOfficeLookup lookup) : INotificationHandler<LetterSentEvent>
{
    public async Task Handle(LetterSentEvent notification, CancellationToken cancellationToken)
    {
        var letter = await lookup.FindLetterAsync(notification.LetterId, cancellationToken);
        if (letter is null)
        {
            return;
        }

        var oldStatus = letter.Status;
        letter.Status = LetterStatus.Delivered;
        letter.DeliveredAt = notification.OccurredAtUtc;

        var receiver = await lookup.FindPersonAsync(cancellationToken, notification.ReceiverId);

        auditService.Record(new TblAuditLog
        {
            Id = IdGenerator.NewId(),
            Action = AuditAction.Delivered,
            ResourceType = "Letter",
            TargetId = notification.LetterId,
            TargetLookupKey = notification.ReceiverId,
            ActorId = "PostOffice",
            ActorRole = "PostOffice",
            TargetPersonId = receiver?.Id ?? notification.ReceiverId,
            TargetPersonName = receiver?.Name,
            LetterTitle = notification.Title,
            Message = PostOfficeMessages.LetterDelivered(
                receiver?.Name ?? notification.ReceiverId,
                notification.Title),
            Changes = LetterEventMapper.Changes(oldStatus, letter.Status),
            ActionDateTime = notification.OccurredAtUtc
        });
    }
}
