using SarTike.Domain.Features.AuditLog;

namespace SarTike.Domain.Events.LetterEvent.Tasks;

/// <summary>
/// Address-book clerk for event handlers.
/// WHY: Handlers need to look up people and the newly-staged letter without duplicating
/// ChangeTracker-first query logic in every handler.
/// </summary>
public interface IPostOfficeLookup
{
    Task<PersonSnapshot?> FindPersonAsync(CancellationToken ct, params string?[] keys);

    Task<TblLetter?> FindLetterAsync(string letterId, CancellationToken ct = default);
}
