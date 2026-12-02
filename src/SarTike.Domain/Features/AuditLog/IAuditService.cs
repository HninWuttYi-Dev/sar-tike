using SarTike.Database.Entities;

namespace SarTike.Domain.Features.AuditLog;

public interface IAuditService
{
    /// <summary>
    /// Stages an audit log entry on the current DbContext unit of work.
    /// Does NOT call SaveChangesAsync; the caller owns the transaction and commit.
    /// </summary>
    void Record(TblAuditLog log);

    Task<Result<List<AuditLogResponse>>> GetAllAsync(CancellationToken ct = default);

    Task<Result<PagedAuditLogResponse>> GetPagedAsync(long? cursor, int pageSize = 5, CancellationToken ct = default);

    Task<Result<List<AuditLogResponse>>> GetByTargetIdAsync(string targetId, CancellationToken ct = default);
}
