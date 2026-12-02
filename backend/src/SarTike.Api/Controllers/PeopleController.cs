using Microsoft.AspNetCore.Mvc;
using SarTike.Api.Extensions;
using SarTike.Domain.Features.Letters;
using SarTike.Domain.Features.People;
using SarTike.Shared;

namespace SarTike.Api.Controllers;

[ApiController]
[Route("api/people")]
public class PeopleController(IPeopleService peopleService) : ControllerBase
{
    /// <summary>
    /// Lists all registered people in the post-office address book.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<List<PersonResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<List<PersonResponse>>>> GetAll(CancellationToken ct) =>
        this.ToActionResult(await peopleService.GetAllAsync(ct));

    /// <summary>
    /// Lists all delivered letters in a person's mailbox, newest first.
    /// </summary>
    [HttpGet("{id}/mailbox")]
    [ProducesResponseType(typeof(Result<List<LetterResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<List<LetterResponse>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<List<LetterResponse>>>> GetMailbox(string id, CancellationToken ct) =>
        this.ToActionResult(await peopleService.GetMailboxAsync(id, ct));
}
