namespace StudentMarks.Api.Models;

public enum ErrorType
{
    None,
    NotFound,
    Invalid,
    Conflict,
    WrongLogin,
    Locked,
    Unavailable
}

// A service returns this instead of throwing an
// exception for normal problems, such as "roll
// number already exists".
// T is the type of the value when it works.
public class ServiceResult<T>
{
    public T? Value { get; private set; }

    public ErrorType Error { get; private set; }

    public string Message { get; private set; } = "";

    public bool Success
    {
        get { return Error == ErrorType.None; }
    }

    public static ServiceResult<T> Ok(T value)
    {
        var result = new ServiceResult<T>();
        result.Value = value;
        return result;
    }

    public static ServiceResult<T> Fail(
        ErrorType error,
        string message)
    {
        var result = new ServiceResult<T>();
        result.Error = error;
        result.Message = message;
        return result;
    }
}
