using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Features.AuditLog;

namespace SarTike.Domain.Events.LetterEvent.Tasks;

/// <summary>
/// Rejected-letter audit department: records why a submission was rejected.
/// Unit-of-work rule: stages changes on the shared AppDbContext and NEVER calls SaveChangesAsync.
/// </summary>
public class LetterRejectedAuditHandler(
    IAuditService auditService,
    IPostOfficeLookup lookup) : INotificationHandler<LetterRejectedEvent>
{
    public async Task Handle(LetterRejectedEvent notification, CancellationToken cancellationToken)
    {
        var receiver = await lookup.FindPersonAsync(cancellationToken, notification.ReceiverId);

        auditService.Record(new TblAuditLog
        {
            Id = IdGenerator.NewId(),
            Action = AuditAction.Rejected,
            ResourceType = "Letter",
            TargetId = notification.LetterId ?? string.Empty,
            TargetLookupKey = notification.ReceiverId ?? string.Empty,
            ActorId = notification.SenderId ?? "Unknown",
            ActorRole = "Sender",
            TargetPersonId = receiver?.Id ?? notification.ReceiverId,
            TargetPersonName = receiver?.Name,
            LetterTitle = string.IsNullOrWhiteSpace(notification.Title) ? null : notification.Title.Trim(),
            Message = PostOfficeMessages.LetterRejected(notification.Reason),
            Reason = notification.Reason,
            ActionDateTime = notification.OccurredAtUtc
        });
    }
}
