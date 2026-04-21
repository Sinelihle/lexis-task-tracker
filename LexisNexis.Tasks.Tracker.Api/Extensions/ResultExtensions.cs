using LexisNexis.Task.Tracker.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace LexisNexis.Tasks.Tracker.Api.Extensions
{
    public static class ResultExtensions
    {
        public static ProblemDetails ToProblemDetails<T>(this Result<T> result, int statusCode = StatusCodes.Status400BadRequest) where T : new() =>
            new()
            {
                Title  = result.ErrorCode,
                Status = statusCode,
                Detail = result.Errors.FirstOrDefault() ?? "An unexpected error occurred."
            };
    }
}
