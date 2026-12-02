using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Features.AuditLog;

namespace SarTike.Domain.Events.LetterEvent.Tasks;

/// <summary>
/// Notification department: records a NOTIFIED entry only if the sender requested notification.
/// Deleting this file still compiles and runs — proving departments are decoupled from LetterService.
/// Unit-of-work rule: stages changes on the shared AppDbContext and NEVER calls SaveChangesAsync.
/// </summary>
public class LetterNotifyHandler(
    IAuditService auditService,
    IPostOfficeLookup lookup) : INotificationHandler<LetterSentEvent>
{
    public async Task Handle(LetterSentEvent notification, CancellationToken cancellationToken)
    {
        if (!notification.NotifyReceiver)
        {
            return;
        }

        var receiver = await lookup.FindPersonAsync(cancellationToken, notification.ReceiverId);

        auditService.Record(new TblAuditLog
        {
            Id = IdGenerator.NewId(),
            Action = AuditAction.Notified,
            ResourceType = "Letter",
            TargetId = notification.LetterId,
            TargetLookupKey = notification.ReceiverId,
            ActorId = "PostOffice",
            ActorRole = "PostOffice",
            TargetPersonId = receiver?.Id ?? notification.ReceiverId,
            TargetPersonName = receiver?.Name,
            LetterTitle = notification.Title,
            Message = PostOfficeMessages.LetterNotified(
                receiver?.Name ?? notification.ReceiverId,
                notification.Title),
            ActionDateTime = notification.OccurredAtUtc
        });
    }
}
