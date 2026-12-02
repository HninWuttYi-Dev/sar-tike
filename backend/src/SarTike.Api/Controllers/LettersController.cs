using Microsoft.AspNetCore.Mvc;
using SarTike.Api.Extensions;
using SarTike.Domain.Features.Letters;
using SarTike.Shared;

namespace SarTike.Api.Controllers;

[ApiController]
[Route("api/letters")]
public class LettersController(ILetterService letterService) : ControllerBase
{
    /// <summary>
    /// Hands a new letter to the post office, which publishes a domain event to independent departments.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<LetterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<LetterResponse>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<LetterResponse>>> Send(
        [FromBody] CreateLetterRequest request,
        CancellationToken ct) =>
        this.ToActionResult(await letterService.SendAsync(request, ct));

    /// <summary>
    /// Lists all accepted/delivered letters, newest first.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<List<LetterResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<List<LetterResponse>>>> GetAll(CancellationToken ct) =>
        this.ToActionResult(await letterService.GetAllAsync(ct));

    /// <summary>
    /// Gets a single letter by its 12-character ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Result<LetterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<LetterResponse>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<LetterResponse>>> GetById(string id, CancellationToken ct) =>
        this.ToActionResult(await letterService.GetByIdAsync(id, ct));
}
