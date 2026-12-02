using System.Net;
using System.Net.Http.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SarTike.Database;
using SarTike.Domain;
using SarTike.Domain.Events.LetterEvent.Dtos;
using SarTike.Domain.Features.AuditLog;
using SarTike.Domain.Features.Letters;
using SarTike.Domain.Features.People;
using SarTike.Shared;

namespace SarTike.IntegrationTests.Integration;

public class LettersEndpointTests
{
    [Fact]
    public async Task PostLetter_WithNotifyTrue_DeliversLetterAndLogsSentDeliveredNotified()
    {
        await using var factory = new SarTikeWebApplicationFactory();
        using var client = factory.CreateClient();

        var people = await GetPeopleAsync(client);
        var sender = people[0];
        var receiver = people[1];

        var postRes = await client.PostAsJsonAsync("/api/letters", new CreateLetterRequest(
            sender.Id, receiver.Id, "စာမေးပွဲသတင်း", "စာမေးပွဲအောင်ပါတယ်", NotifyReceiver: true));

        Assert.Equal(HttpStatusCode.OK, postRes.StatusCode);
        var letterBody = await postRes.Content.ReadFromJsonAsync<ResultDto<LetterResponse>>();
        Assert.NotNull(letterBody?.Data);
        Assert.Equal(LetterStatus.Delivered.ToString(), letterBody.Data.Status);

        var logs = await GetAuditLogsAsync(client);
        var actions = logs.Select(l => l.Action).ToList();
        Assert.Contains(AuditAction.Sent.ToString(), actions);
        Assert.Contains(AuditAction.Delivered.ToString(), actions);
        Assert.Contains(AuditAction.Notified.ToString(), actions);

        var mailboxRes = await client.GetFromJsonAsync<ResultDto<List<LetterResponse>>>($"/api/people/{receiver.Id}/mailbox");
        Assert.NotNull(mailboxRes?.Data);
        var deliveredLetter = Assert.Single(mailboxRes.Data);
        Assert.Equal(letterBody.Data.Id, deliveredLetter.Id);
    }

    [Fact]
    public async Task PostLetter_WithNotifyFalse_LogsSentAndDeliveredOnly()
    {
        await using var factory = new SarTikeWebApplicationFactory();
        using var client = factory.CreateClient();

        var people = await GetPeopleAsync(client);
        var postRes = await client.PostAsJsonAsync("/api/letters", new CreateLetterRequest(
            people[0].Id, people[1].Id, "အသိပေးစာ", "အစည်းအဝေးရှိပါတယ်", NotifyReceiver: false));

        Assert.Equal(HttpStatusCode.OK, postRes.StatusCode);

        var logs = await GetAuditLogsAsync(client);
        var actions = logs.Select(l => l.Action).ToList();
        Assert.Contains(AuditAction.Sent.ToString(), actions);
        Assert.Contains(AuditAction.Delivered.ToString(), actions);
        Assert.DoesNotContain(AuditAction.Notified.ToString(), actions);
    }

    [Fact]
    public async Task PostLetter_WhenSenderEqualsReceiver_Returns400AndLogsRejectedWithoutSavingLetter()
    {
        await using var factory = new SarTikeWebApplicationFactory();
        using var client = factory.CreateClient();

        var people = await GetPeopleAsync(client);
        var samePerson = people[0];

        var postRes = await client.PostAsJsonAsync("/api/letters", new CreateLetterRequest(
            samePerson.Id, samePerson.Id, "ကိုယ့်ဆီကိုယ်", "စမ်းသပ်စာ", NotifyReceiver: true));

        Assert.Equal(HttpStatusCode.BadRequest, postRes.StatusCode);
        var body = await postRes.Content.ReadFromJsonAsync<ResultDto<LetterResponse>>();
        Assert.NotNull(body);
        Assert.False(body.IsSuccess);
        Assert.Equal(PostOfficeMessages.SameSenderAndReceiver, body.Message);

        var lettersRes = await client.GetFromJsonAsync<ResultDto<List<LetterResponse>>>("/api/letters");
        Assert.NotNull(lettersRes?.Data);
        Assert.Empty(lettersRes.Data);

        var logs = await GetAuditLogsAsync(client);
        var rejected = Assert.Single(logs);
        Assert.Equal(AuditAction.Rejected.ToString(), rejected.Action);
    }

    [Fact]
    public async Task PostLetter_WhenHandlerThrows_RollsBackLetterAndAllAuditLogs()
    {
        await using var factory = new SarTikeWebApplicationFactory(services =>
        {
            services.AddTransient<INotificationHandler<LetterSentEvent>, ThrowingTestHandler>();
        });
        using var client = factory.CreateClient();

        var people = await GetPeopleAsync(client);
        var postRes = await client.PostAsJsonAsync("/api/letters", new CreateLetterRequest(
            people[0].Id, people[1].Id, "Atomicity Test", "Should roll back completely", NotifyReceiver: true));

        Assert.Equal(HttpStatusCode.BadRequest, postRes.StatusCode);

        var lettersRes = await client.GetFromJsonAsync<ResultDto<List<LetterResponse>>>("/api/letters");
        Assert.NotNull(lettersRes?.Data);
        Assert.Empty(lettersRes.Data);

        var logs = await GetAuditLogsAsync(client);
        Assert.Empty(logs);
    }

    [Fact]
    public async Task GetAuditLogsByTarget_WorksForBothLetterIdAndReceiverId()
    {
        await using var factory = new SarTikeWebApplicationFactory();
        using var client = factory.CreateClient();

        var people = await GetPeopleAsync(client);
        var receiver = people[2];

        var postRes = await client.PostAsJsonAsync("/api/letters", new CreateLetterRequest(
            people[0].Id, receiver.Id, "Target Lookup", "Testing target lookup", NotifyReceiver: true));
        var letterBody = await postRes.Content.ReadFromJsonAsync<ResultDto<LetterResponse>>();
        var letterId = letterBody!.Data!.Id;

        var byLetterRes = await client.GetFromJsonAsync<ResultDto<List<AuditLogResponse>>>($"/api/audit-logs/target/{letterId}");
        var byReceiverRes = await client.GetFromJsonAsync<ResultDto<List<AuditLogResponse>>>($"/api/audit-logs/target/{receiver.Id}");

        Assert.Equal(3, byLetterRes!.Data!.Count);
        Assert.Equal(3, byReceiverRes!.Data!.Count);
        Assert.Equal(
            [AuditAction.Notified.ToString(), AuditAction.Delivered.ToString(), AuditAction.Sent.ToString()],
            byLetterRes.Data.Select(x => x.Action).ToArray());
    }

    [Fact]
    public async Task GetAuditLogsPaged_SupportsCursorPaginationNewestFirst()
    {
        await using var factory = new SarTikeWebApplicationFactory();
        using var client = factory.CreateClient();

        var people = await GetPeopleAsync(client);
        await client.PostAsJsonAsync("/api/letters", new CreateLetterRequest(
            people[0].Id, people[1].Id, "First", "Body 1", NotifyReceiver: true));

        var page1 = await client.GetFromJsonAsync<ResultDto<PagedAuditLogResponse>>("/api/audit-logs/paged?pageSize=2");
        Assert.NotNull(page1?.Data);
        Assert.Equal(2, page1.Data.Items.Count);
        Assert.True(page1.Data.HasMore);
        Assert.NotNull(page1.Data.NextCursor);
        Assert.Equal(
            [AuditAction.Notified.ToString(), AuditAction.Delivered.ToString()],
            page1.Data.Items.Select(x => x.Action).ToArray());

        var page2 = await client.GetFromJsonAsync<ResultDto<PagedAuditLogResponse>>(
            $"/api/audit-logs/paged?cursor={page1.Data.NextCursor}&pageSize=2");
        Assert.NotNull(page2?.Data);
        var last = Assert.Single(page2.Data.Items);
        Assert.False(page2.Data.HasMore);
        Assert.Equal(AuditAction.Sent.ToString(), last.Action);
    }

    private static async Task<List<PersonResponse>> GetPeopleAsync(HttpClient client)
    {
        var res = await client.GetFromJsonAsync<ResultDto<List<PersonResponse>>>("/api/people");
        return res!.Data!;
    }

    private static async Task<List<AuditLogResponse>> GetAuditLogsAsync(HttpClient client)
    {
        var res = await client.GetFromJsonAsync<ResultDto<List<AuditLogResponse>>>("/api/audit-logs");
        return res!.Data!;
    }

    private sealed class ThrowingTestHandler : INotificationHandler<LetterSentEvent>
    {
        public Task Handle(LetterSentEvent notification, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Simulated department failure");
    }

    // Simple deserialization DTO because Result<T> has a protected/private constructor.
    private sealed record ResultDto<T>(bool IsSuccess, bool IsFailure, string Message, T? Data);
}
