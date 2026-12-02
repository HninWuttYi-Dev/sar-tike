using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Features.AuditLog;

namespace SarTike.Domain.Events.LetterEvent.Tasks;

/// <summary>
/// Audit department: records a SENT entry when the post office accepts a letter.
/// Unit-of-work rule: handlers ONLY stage changes on the shared scoped AppDbContext and
/// NEVER call SaveChangesAsync. LetterService owns the single SaveChangesAsync + commit.
/// </summary>
public class LetterAuditHandler(
    IAuditService auditService,
    IPostOfficeLookup lookup) : INotificationHandler<LetterSentEvent>
{
    public async Task Handle(LetterSentEvent notification, CancellationToken cancellationToken)
    {
        var sender = await lookup.FindPersonAsync(cancellationToken, notification.SenderId);
        var receiver = await lookup.FindPersonAsync(cancellationToken, notification.ReceiverId);

        auditService.Record(new TblAuditLog
        {
            Id = IdGenerator.NewId(),
            Action = AuditAction.Sent,
            ResourceType = "Letter",
            TargetId = notification.LetterId,
            TargetLookupKey = notification.ReceiverId,
            ActorId = notification.SenderId,
            ActorRole = "Sender",
            TargetPersonId = receiver?.Id ?? notification.ReceiverId,
            TargetPersonName = receiver?.Name,
            LetterTitle = notification.Title,
            Message = PostOfficeMessages.LetterSent(
                sender?.Name ?? notification.SenderId,
                receiver?.Name ?? notification.ReceiverId,
                notification.Title),
            ActionDateTime = notification.OccurredAtUtc
        });
    }
}
