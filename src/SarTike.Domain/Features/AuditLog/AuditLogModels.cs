namespace SarTike.Domain.Features.AuditLog;

public record ChangeRecord(string Field, string? OldValue, string? NewValue);

public record PersonSnapshot(string Id, string Name, string? MobileNo);

public record AuditLogResponse(
    string Id,
    long Sequence,
    string Action,
    string ResourceType,
    string TargetId,
    string TargetLookupKey,
    string ActorId,
    string ActorRole,
    string? TargetPersonId,
    string? TargetPersonName,
    string? LetterTitle,
    string Message,
    string? Changes,
    string? Reason,
    DateTimeOffset ActionDateTime);

public record PagedAuditLogResponse(
    List<AuditLogResponse> Items,
    long? NextCursor,
    bool HasMore,
    int PageSize);
