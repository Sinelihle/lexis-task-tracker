using LexisNexis.Task.Tracker.Application.Common.Dtos;

namespace LexisNexis.Task.Tracker.Application.Common
{
    public class Result<T> where T : new()
    {
        public Result() { }

        public Result(T value)
        {
            Value = value;
        }

        public T Value { get; set; } = new T();
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; set; } = [];
        public string ErrorsString => string.Join(", ", Errors);
        public string ErrorCode { get; set; } = string.Empty;

        public Result<T> Fail()
        {
            IsValid = false;
            return this;
        }

        public Result<T> AddError(string error, string errorCode)
        {
            ErrorCode = errorCode;
            Errors.Add(error);
            return this;
        }

        public Result<T> AddErrors(IEnumerable<string> errors, string errorCode)
        {
            ErrorCode = errorCode;
            Errors.AddRange(errors);
            return this;
        }

        public GlobalErrorResponseDto BuildError() =>
            new()
            {
                ErrorCode = ErrorCode,
                ErrorDesc = Errors.FirstOrDefault()
                    ?? "An unhandled exception occurred. Please contact the Helpdesk for assistance. Thank you."
            };
    }
}
