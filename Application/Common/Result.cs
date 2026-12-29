namespace Application.Common;

public enum ErrorType
{
    /// <summary>La petición no cumple una regla.</summary>
    Rule,
    /// <summary>Lo que se pide no existe o no es de quien lo pide.</summary>
    NotFound
}

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; }
    public ErrorType ErrorType { get; }

    protected Result(bool isSuccess, string error, ErrorType errorType = ErrorType.Rule)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, string.Empty);
    public static Result Failure(string error) => new(false, error);
    public static Result NotFound(string error) => new(false, error, ErrorType.NotFound);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("No se puede acceder al valor de un resultado fallido.");

    private Result(TValue? value, bool isSuccess, string error, ErrorType errorType = ErrorType.Rule)
        : base(isSuccess, error, errorType)
    {
        _value = value;
    }

    public static Result<TValue> Success(TValue value) => new(value, true, string.Empty);
    public new static Result<TValue> Failure(string error) => new(default, false, error);
    public new static Result<TValue> NotFound(string error) => new(default, false, error, ErrorType.NotFound);

    /// <summary>Pasa el fallo de otro resultado sin perder su tipo.</summary>
    public static Result<TValue> From(Result failed) => new(default, false, failed.Error, failed.ErrorType);

    public static implicit operator Result<TValue>(TValue value) => Success(value);
}
