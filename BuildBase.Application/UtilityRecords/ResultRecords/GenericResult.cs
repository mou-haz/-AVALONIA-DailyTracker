namespace DailyTracker.Base.Application;

public sealed record Result<T>(
    ResultType ResultType,
    string Message,
    string Description,
    Exception Exception = null,
    T Value = default)
    : Result(ResultType, Message, Description, Exception)
{
    public static Result<T> Ok(T result = default(T)) => Ok(null, null, result);
    public static Result<T> Ok(string message = null, string description = null, T result = default) => 
        new(ResultType.Ok, message, description, Value: result);

    public static Result<T> Warning(string message = null, string description = null, T result = default) => 
        new(ResultType.Warning, message, description, Value: result);

    public static Result<T> Error(string message = null, string description = null, T result = default) =>
        new(ResultType.Error, message, description, Value: result);
    public static Result<T> Error(Exception ex, T result = default) =>
        new(ResultType.Error, ex.Message, ex.ToString(), ex, result);
}