using SarTike.Database.Entities;
using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Events.LetterEvent.Tasks;
using SarTike.Domain.Features.AuditLog;
using SarTike.Shared;

namespace SarTike.IntegrationTests.Unit;

public class LetterNotifyHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotifyReceiverIsFalse_DoesNotRecordAuditLog()
    {
        var fakeAudit = new FakeAuditService();
        var fakeLookup = new FakePostOfficeLookup();
        var handler = new LetterNotifyHandler(fakeAudit, fakeLookup);

        var evt = new LetterSentEvent(
            LetterId: "letter123456",
            SenderId: "sender123456",
            ReceiverId: "recv12345678",
            Title: "မင်္ဂလာပါ",
            NotifyReceiver: false,
            OccurredAtUtc: DateTime.UtcNow);

        await handler.Handle(evt, CancellationToken.None);

        Assert.Empty(fakeAudit.RecordedLogs);
    }

    [Fact]
    public async Task Handle_WhenNotifyReceiverIsTrue_RecordsNotifiedAuditLog()
    {
        var fakeAudit = new FakeAuditService();
        var fakeLookup = new FakePostOfficeLookup();
        var handler = new LetterNotifyHandler(fakeAudit, fakeLookup);

        var evt = new LetterSentEvent(
            LetterId: "letter123456",
            SenderId: "sender123456",
            ReceiverId: "recv12345678",
            Title: "မင်္ဂလာပါ",
            NotifyReceiver: true,
            OccurredAtUtc: DateTime.UtcNow);

        await handler.Handle(evt, CancellationToken.None);

        var log = Assert.Single(fakeAudit.RecordedLogs);
        Assert.Equal(SarTike.Database.AuditAction.Notified, log.Action);
    }

    private sealed class FakeAuditService : IAuditService
    {
        public List<TblAuditLog> RecordedLogs { get; } = [];

        public void Record(TblAuditLog log) => RecordedLogs.Add(log);

        public Task<Result<List<AuditLogResponse>>> GetAllAsync(CancellationToken ct = default) =>
            Task.FromResult(Result<List<AuditLogResponse>>.Success([]));

        public Task<Result<PagedAuditLogResponse>> GetPagedAsync(long? cursor, int pageSize = 5, CancellationToken ct = default) =>
            Task.FromResult(Result<PagedAuditLogResponse>.Success(new PagedAuditLogResponse([], null, false, pageSize)));

        public Task<Result<List<AuditLogResponse>>> GetByTargetIdAsync(string targetId, CancellationToken ct = default) =>
            Task.FromResult(Result<List<AuditLogResponse>>.Success([]));
    }

    private sealed class FakePostOfficeLookup : IPostOfficeLookup
    {
        public Task<PersonSnapshot?> FindPersonAsync(CancellationToken ct, params string?[] keys) =>
            Task.FromResult<PersonSnapshot?>(new PersonSnapshot("recv12345678", "မမေ", null));

        public Task<TblLetter?> FindLetterAsync(string letterId, CancellationToken ct = default) =>
            Task.FromResult<TblLetter?>(null);
    }
}
