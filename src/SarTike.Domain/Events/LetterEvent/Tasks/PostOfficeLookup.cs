using SarTike.Domain.Features.AuditLog;

namespace SarTike.Domain.Events.LetterEvent.Tasks;

/// <summary>
/// Looks up people and letters, checking EF Core's ChangeTracker BEFORE querying SQLite.
/// WHY: When notification handlers run, LetterService has only called dbContext.Letters.Add(letter)
/// and has NOT called SaveChangesAsync yet. A pure database query would return null for the new letter.
/// </summary>
public class PostOfficeLookup(AppDbContext dbContext) : IPostOfficeLookup
{
    public async Task<PersonSnapshot?> FindPersonAsync(CancellationToken ct, params string?[] keys)
    {
        foreach (var rawKey in keys)
        {
            if (string.IsNullOrWhiteSpace(rawKey))
            {
                continue;
            }

            // SQLite rule: normalise keys with Trim().ToLowerInvariant() and compare with ToLower().
            var normalized = rawKey.Trim().ToLowerInvariant();

            // Check ChangeTracker first in case a person was staged in the current unit of work.
            var tracked = dbContext.ChangeTracker.Entries<TblPerson>()
                .Select(e => e.Entity)
                .FirstOrDefault(p => p.Id.ToLowerInvariant() == normalized);

            if (tracked is not null)
            {
                return new PersonSnapshot(tracked.Id, tracked.Name, tracked.MobileNo);
            }

            var fromDb = await dbContext.People
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id.ToLower() == normalized, ct);

            if (fromDb is not null)
            {
                return new PersonSnapshot(fromDb.Id, fromDb.Name, fromDb.MobileNo);
            }
        }

        return null;
    }

    public async Task<TblLetter?> FindLetterAsync(string letterId, CancellationToken ct = default)
    {
        var normalized = letterId.Trim().ToLowerInvariant();

        // Check ChangeTracker first: the letter is staged (Added) and not yet in SQLite.
        var tracked = dbContext.ChangeTracker.Entries<TblLetter>()
            .Select(e => e.Entity)
            .FirstOrDefault(l => l.Id.ToLowerInvariant() == normalized);

        if (tracked is not null)
        {
            return tracked;
        }

        // Return a TRACKED entity so DeliveryHandler can update Status and DeliveredAt.
        return await dbContext.Letters
            .FirstOrDefaultAsync(l => l.Id.ToLower() == normalized, ct);
    }
}
