using LibrarySystem.Results;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    // Base controller بيحوّل الـ GenericResult لنفس الـ HTTP status المناسب
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult FromResult<T>(GenericResult<T> result, int successStatusCode = StatusCodes.Status200OK)
        {
            if (result.IsSuccess)
                return StatusCode(successStatusCode, result);

            return result.ErrorCode switch
            {
                Result.NotFound => NotFound(result),
                Result.Conflict => Conflict(result),
                _ => BadRequest(result)
            };
        }
    }
}
