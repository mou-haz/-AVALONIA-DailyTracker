namespace DailyTracker.Base.Application;

public record Result(ResultType ResultType, string Message, string Description, Exception Exception)
{
    public bool IsOk => ResultType == ResultType.Ok;
    public bool IsError => ResultType == ResultType.Error;

    public static Result Ok()
    {
        return Ok(null, null);
    }

    public static Result Ok(string message = null, string description = null)
    {
        return new Result(ResultType.Ok, message, description, default);
    }

    public static Result Warning(string message, string description = null)
    {
        return new Result(ResultType.Warning, message, description, default);
    }

    public static Result Error(string message, string description = null)
    {
        return new Result(ResultType.Error, message, description, default);
    }
    public static Result Error(Exception ex)
    {
        return new Result(ResultType.Error, ex.Message, ex.GetExceptionDescription(), ex);
    }

    public override string ToString()
    {
        return $"{Message}\r\n{Description}";
    }
}