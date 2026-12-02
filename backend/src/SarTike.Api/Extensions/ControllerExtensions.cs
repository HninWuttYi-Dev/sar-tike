using Microsoft.AspNetCore.Mvc;
using SarTike.Shared;

namespace SarTike.Api.Extensions;

public static class ControllerExtensions
{
    public static ActionResult<Result<T>> ToActionResult<T>(this ControllerBase controller, Result<T> result) =>
        result.IsSuccess ? controller.Ok(result) : controller.BadRequest(result);
}
