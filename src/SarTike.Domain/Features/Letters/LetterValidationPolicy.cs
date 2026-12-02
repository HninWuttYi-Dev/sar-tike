namespace SarTike.Domain.Features.Letters;

/// <summary>
/// Validates letter submissions and returns Result failures (never exceptions) for expected rules.
/// </summary>
public class LetterValidationPolicy(AppDbContext dbContext)
{
    public async Task<(Result Result, TblPerson? Sender, TblPerson? Receiver)> ValidateAsync(
        CreateLetterRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return (Result.Failure(PostOfficeMessages.EmptyTitle), null, null);
        }

        if (string.IsNullOrWhiteSpace(request.Body))
        {
            return (Result.Failure(PostOfficeMessages.EmptyBody), null, null);
        }

        var senderKey = (request.SenderId ?? string.Empty).Trim().ToLowerInvariant();
        var receiverKey = (request.ReceiverId ?? string.Empty).Trim().ToLowerInvariant();

        if (!string.IsNullOrEmpty(senderKey) && senderKey == receiverKey)
        {
            return (Result.Failure(PostOfficeMessages.SameSenderAndReceiver), null, null);
        }

        // SQLite rule: compare normalised keys with ToLower().
        var sender = string.IsNullOrEmpty(senderKey)
            ? null
            : await dbContext.People.AsNoTracking().FirstOrDefaultAsync(p => p.Id.ToLower() == senderKey, ct);

        if (sender is null)
        {
            return (Result.Failure(PostOfficeMessages.SenderNotFound), null, null);
        }

        var receiver = string.IsNullOrEmpty(receiverKey)
            ? null
            : await dbContext.People.AsNoTracking().FirstOrDefaultAsync(p => p.Id.ToLower() == receiverKey, ct);

        if (receiver is null)
        {
            return (Result.Failure(PostOfficeMessages.ReceiverNotFound), sender, null);
        }

        return (Result.Success(), sender, receiver);
    }
}
