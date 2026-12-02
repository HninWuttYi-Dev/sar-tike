using Microsoft.Extensions.Logging;
using SarTike.Domain.Events.LetterEvent.Dtos;

namespace SarTike.Domain.Features.Letters;

/// <summary>
/// Accepts letters from senders and hands them off to the post office (MediatR IPublisher).
/// WHY: LetterService never references audit, delivery, or notification types directly;
/// adding or removing a department handler requires zero changes here.
/// </summary>
public class LetterService(
    AppDbContext dbContext,
    IPublisher publisher,
    ILogger<LetterService> logger,
    LetterValidationPolicy validationPolicy) : ILetterService
{
    public async Task<Result<LetterResponse>> SendAsync(CreateLetterRequest request, CancellationToken ct = default)
    {
        var (validation, sender, receiver) = await validationPolicy.ValidateAsync(request, ct);
        var nowUtc = DateTime.UtcNow;

        if (validation.IsFailure)
        {
            // Publish rejection so the audit department can record why it was turned away.
            await publisher.Publish(
                new LetterRejectedEvent(
                    null,
                    string.IsNullOrWhiteSpace(request.SenderId) ? null : request.SenderId.Trim(),
                    string.IsNullOrWhiteSpace(request.ReceiverId) ? null : request.ReceiverId.Trim(),
                    string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim(),
                    validation.Message,
                    nowUtc),
                ct);

            await dbContext.SaveChangesAsync(ct);
            return Result<LetterResponse>.Failure(validation.Message);
        }

        var letter = new TblLetter
        {
            Id = IdGenerator.NewId(),
            SenderId = sender!.Id,
            ReceiverId = receiver!.Id,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            Status = LetterStatus.AcceptedByPostOffice,
            NotifyReceiver = request.NotifyReceiver,
            CreatedAt = nowUtc
        };

        var sentEvent = new LetterSentEvent(
            letter.Id,
            letter.SenderId,
            letter.ReceiverId,
            letter.Title,
            letter.NotifyReceiver,
            nowUtc);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
        try
        {
            // Stage the letter in ChangeTracker (NOT saved yet) so handlers and letter commit atomically.
            dbContext.Letters.Add(letter);

            await publisher.Publish(sentEvent, ct);

            await dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            logger.LogError(ex, "Failed to send letter from {SenderId} to {ReceiverId}", sender.Id, receiver.Id);
            return Result<LetterResponse>.Failure(PostOfficeMessages.UnexpectedSendError);
        }

        // Build response from in-memory state; never re-query the DB to guess what handlers did.
        return Result<LetterResponse>.Success(ToResponse(letter, sender.Name, receiver.Name, sentEvent));
    }

    public async Task<Result<List<LetterResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var people = await dbContext.People
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Id, p => p.Name, ct);

        var letters = await dbContext.Letters
            .AsNoTracking()
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync(ct);

        var responses = letters
            .Select(l => ToResponse(
                l,
                people.GetValueOrDefault(l.SenderId, l.SenderId),
                people.GetValueOrDefault(l.ReceiverId, l.ReceiverId)))
            .ToList();

        return Result<List<LetterResponse>>.Success(responses);
    }

    public async Task<Result<LetterResponse>> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var normalized = id.Trim().ToLowerInvariant();
        var letter = await dbContext.Letters
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id.ToLower() == normalized, ct);

        if (letter is null)
        {
            return Result<LetterResponse>.Failure(PostOfficeMessages.LetterNotFound);
        }

        var people = await dbContext.People
            .AsNoTracking()
            .Where(p => p.Id == letter.SenderId || p.Id == letter.ReceiverId)
            .ToDictionaryAsync(p => p.Id, p => p.Name, ct);

        return Result<LetterResponse>.Success(
            ToResponse(
                letter,
                people.GetValueOrDefault(letter.SenderId, letter.SenderId),
                people.GetValueOrDefault(letter.ReceiverId, letter.ReceiverId)));
    }

    internal static LetterResponse ToResponse(
        TblLetter letter,
        string senderName,
        string receiverName,
        LetterSentEvent? eventPayload = null) =>
        new(
            letter.Id,
            letter.SenderId,
            senderName,
            letter.ReceiverId,
            receiverName,
            letter.Title,
            letter.Body,
            letter.Status.ToString(),
            letter.NotifyReceiver,
            new DateTimeOffset(DateTime.SpecifyKind(letter.CreatedAt, DateTimeKind.Utc)),
            letter.DeliveredAt.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(letter.DeliveredAt.Value, DateTimeKind.Utc))
                : null,
            eventPayload);
}
