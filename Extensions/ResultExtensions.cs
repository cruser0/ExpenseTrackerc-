using ExpenseTrackerC_.Common;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerC_.Extensions
{
    public static class ResultExtensions
    {
        /// <summary>Maps a failed Result to the appropriate HTTP status code. Only call when !result.IsSuccess.</summary>
        public static ObjectResult ToErrorActionResult(this Result result)
        {
            var statusCode = result.ErrorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,
            };

            return new ObjectResult(new { error = result.Error }) { StatusCode = statusCode };
        }
    }
}
