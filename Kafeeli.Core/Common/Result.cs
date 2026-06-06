namespace Kafeeli.Core.Common;

// Result<T> is a simple teaching-friendly response wrapper for service methods.
// It lets services clearly say whether an operation succeeded, what message to show,
// and what data or validation errors should be returned to the controller.
public class Result<T>
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; }

    public List<string> Errors { get; set; } = new();

    public static Result<T> SuccessResult(T data, string message)
    {
        return new Result<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static Result<T> SuccessResult(string message)
    {
        return new Result<T>
        {
            Success = true,
            Message = message
        };
    }

    public static Result<T> Failure(string message)
    {
        return new Result<T>
        {
            Success = false,
            Message = message
        };
    }

    public static Result<T> Failure(List<string> errors, string message)
    {
        return new Result<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}
