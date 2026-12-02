using Microsoft.AspNetCore.Mvc;
using SarTike.Api.Extensions;
using SarTike.Domain.Features.AuditLog;
using SarTike.Shared;

namespace SarTike.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
public class AuditLogsController(IAuditService auditService) : ControllerBase
{
    /// <summary>
    /// Lists all post-office audit log entries, newest first.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<List<AuditLogResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<List<AuditLogResponse>>>> GetAll(CancellationToken ct) =>
        this.ToActionResult(await auditService.GetAllAsync(ct));

    /// <summary>
    /// Lists audit log entries using cursor-based pagination (newest first, keyed by Sequence).
    /// </summary>
    [HttpGet("paged")]
    [ProducesResponseType(typeof(Result<PagedAuditLogResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<PagedAuditLogResponse>>> GetPaged(
        [FromQuery] long? cursor = null,
        [FromQuery] int pageSize = 5,
        CancellationToken ct = default) =>
        this.ToActionResult(await auditService.GetPagedAsync(cursor, pageSize, ct));

    /// <summary>
    /// Lists audit log entries matching a letter ID or receiver person ID, newest first.
    /// </summary>
    [HttpGet("target/{targetId}")]
    [ProducesResponseType(typeof(Result<List<AuditLogResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<List<AuditLogResponse>>>> GetByTargetId(string targetId, CancellationToken ct) =>
        this.ToActionResult(await auditService.GetByTargetIdAsync(targetId, ct));
}
