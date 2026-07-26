namespace ExpenseTrackerC_.Common
{
    /// <summary>
    /// Distinguishes *why* a Result failed, so API layers can map it to the
    /// right HTTP status without the service layer knowing about HTTP at all.
    /// </summary>
    public enum ErrorType
    {
        Validation,
        NotFound,
        Forbidden,
        Conflict,
        Unexpected,
    }

    /// <summary>
    /// Represents the outcome of an operation that can fail in expected,
    /// business-rule ways (invalid split totals, not a family member, etc.)
    /// without resorting to exceptions for control flow.
    /// </summary>
    public class Result
    {
        public bool IsSuccess { get; }
        public string? Error { get; }
        public ErrorType ErrorType { get; }

        protected Result(bool isSuccess, string? error, ErrorType errorType)
        {
            IsSuccess = isSuccess;
            Error = error;
            ErrorType = errorType;
        }

        public static Result Success() => new(true, null, default);

        public static Result Failure(string error, ErrorType errorType = ErrorType.Validation) =>
            new(false, error, errorType);
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        private Result(bool isSuccess, T? value, string? error, ErrorType errorType)
            : base(isSuccess, error, errorType)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new(true, value, null, default);

        public static new Result<T> Failure(string error, ErrorType errorType = ErrorType.Validation) =>
            new(false, default, error, errorType);
    }
}
