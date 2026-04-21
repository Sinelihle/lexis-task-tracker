using FluentValidation.Results;

namespace LexisNexis.Task.Tracker.Application.Common
{
    public abstract class RequestHandlerBase
    {
        protected static Result<T> InvalidValidationResponse<T>(ValidationResult validationResult) where T : new()
        {
            var errors = validationResult.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}").ToList();
            return new Result<T>().Fail().AddErrors(errors, "1");
        }
    }
}
