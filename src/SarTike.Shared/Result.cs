namespace SarTike.Shared;

/// <summary>
/// Represents the outcome of an operation without throwing exceptions for expected business/validation failures.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Message { get; }

    protected Result(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public static Result Success(string message = "") => new(true, message);

    public static Result Failure(string message) => new(false, message);

    public static Result<T> Success<T>(T data, string message = "") => Result<T>.Success(data, message);

    public static Result<T> Failure<T>(string message) => Result<T>.Failure(message);
}

/// <summary>
/// Represents the outcome of an operation that returns a payload of type <typeparamref name="T"/>.
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; }

    private Result(bool isSuccess, T? data, string message)
        : base(isSuccess, message)
    {
        Data = data;
    }

    public static Result<T> Success(T data, string message = "") => new(true, data, message);

    public new static Result<T> Failure(string message) => new(false, default, message);
}
