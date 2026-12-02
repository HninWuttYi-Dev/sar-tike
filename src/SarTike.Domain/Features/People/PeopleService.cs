using SarTike.Domain.Features.Letters;

namespace SarTike.Domain.Features.People;

/// <summary>
/// Read-only queries for people and their delivered mailboxes.
/// </summary>
public class PeopleService(AppDbContext dbContext) : IPeopleService
{
    public async Task<Result<List<PersonResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var people = await dbContext.People
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new PersonResponse(p.Id, p.Name, p.MobileNo))
            .ToListAsync(ct);

        return Result<List<PersonResponse>>.Success(people);
    }

    public async Task<Result<List<LetterResponse>>> GetMailboxAsync(string personId, CancellationToken ct = default)
    {
        var normalized = personId.Trim().ToLowerInvariant();
        var receiver = await dbContext.People
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id.ToLower() == normalized, ct);

        if (receiver is null)
        {
            return Result<List<LetterResponse>>.Failure(PostOfficeMessages.PersonNotFound);
        }

        var people = await dbContext.People
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Id, p => p.Name, ct);

        var letters = await dbContext.Letters
            .AsNoTracking()
            .Where(l => l.ReceiverId == receiver.Id && l.Status == LetterStatus.Delivered)
            .OrderByDescending(l => l.DeliveredAt ?? l.CreatedAt)
            .ToListAsync(ct);

        var responses = letters
            .Select(l => LetterService.ToResponse(
                l,
                people.GetValueOrDefault(l.SenderId, l.SenderId),
                receiver.Name))
            .ToList();

        return Result<List<LetterResponse>>.Success(responses);
    }
}
