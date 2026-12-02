using SarTike.Domain.Features.Letters;

namespace SarTike.Domain.Features.People;

public record PersonResponse(string Id, string Name, string? MobileNo);

public interface IPeopleService
{
    Task<Result<List<PersonResponse>>> GetAllAsync(CancellationToken ct = default);

    Task<Result<List<LetterResponse>>> GetMailboxAsync(string personId, CancellationToken ct = default);
}
