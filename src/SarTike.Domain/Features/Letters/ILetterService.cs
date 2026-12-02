namespace SarTike.Domain.Features.Letters;

public interface ILetterService
{
    Task<Result<LetterResponse>> SendAsync(CreateLetterRequest request, CancellationToken ct = default);

    Task<Result<List<LetterResponse>>> GetAllAsync(CancellationToken ct = default);

    Task<Result<LetterResponse>> GetByIdAsync(string id, CancellationToken ct = default);
}
