namespace SarTike.Domain.Features.AuditLog;

/// <summary>
/// Reads and stages audit history records.
/// WHY: Kept completely free of MediatR so the audit read/write API has no event-bus coupling.
/// </summary>
public class AuditLogService(AppDbContext dbContext) : IAuditService
{
    public void Record(TblAuditLog log)
    {
        // Only stage on the shared DbContext; LetterService commits the unit of work.
        dbContext.AuditLogs.Add(log);
    }

    public async Task<Result<List<AuditLogResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var logs = await dbContext.AuditLogs
            .AsNoTracking()
            .OrderByDescending(x => x.ActionDateTime)
            .ThenByDescending(x => x.Sequence)
            .ToListAsync(ct);

        return Result<List<AuditLogResponse>>.Success(logs.Select(ToResponse).ToList());
    }

    public async Task<Result<PagedAuditLogResponse>> GetPagedAsync(
        long? cursor,
        int pageSize = 5,
        CancellationToken ct = default)
    {
        var clampedSize = Math.Clamp(pageSize, 1, 50);

        var query = dbContext.AuditLogs.AsNoTracking();
        if (cursor.HasValue)
        {
            // Cursor-based pagination on monotonic Sequence (newest first).
            query = query.Where(x => x.Sequence < cursor.Value);
        }

        var rows = await query
            .OrderByDescending(x => x.Sequence)
            .Take(clampedSize + 1)
            .ToListAsync(ct);

        var hasMore = rows.Count > clampedSize;
        var items = rows.Take(clampedSize).Select(ToResponse).ToList();
        var nextCursor = hasMore && items.Count > 0 ? items[^1].Sequence : (long?)null;

        return Result<PagedAuditLogResponse>.Success(
            new PagedAuditLogResponse(items, nextCursor, hasMore, clampedSize));
    }

    public async Task<Result<List<AuditLogResponse>>> GetByTargetIdAsync(string targetId, CancellationToken ct = default)
    {
        // SQLite rule: normalise lookup key with Trim().ToLowerInvariant() and compare with ToLower().
        var normalized = targetId.Trim().ToLowerInvariant();

        var logs = await dbContext.AuditLogs
            .AsNoTracking()
            .Where(x =>
                x.TargetId.ToLower() == normalized ||
                (x.TargetPersonId != null && x.TargetPersonId.ToLower() == normalized) ||
                x.TargetLookupKey.ToLower() == normalized)
            .OrderByDescending(x => x.ActionDateTime)
            .ThenByDescending(x => x.Sequence)
            .ToListAsync(ct);

        return Result<List<AuditLogResponse>>.Success(logs.Select(ToResponse).ToList());
    }

    private static AuditLogResponse ToResponse(TblAuditLog log) =>
        new(
            log.Id,
            log.Sequence,
            log.Action.ToString(),
            log.ResourceType,
            log.TargetId,
            log.TargetLookupKey,
            log.ActorId,
            log.ActorRole,
            log.TargetPersonId,
            log.TargetPersonName,
            log.LetterTitle,
            log.Message,
            log.Changes,
            log.Reason,
            // SQLite stores UTC DateTime; convert to DateTimeOffset only for the API response.
            new DateTimeOffset(DateTime.SpecifyKind(log.ActionDateTime, DateTimeKind.Utc)));
}
