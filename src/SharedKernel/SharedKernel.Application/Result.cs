namespace SharedKernel.Application;

public readonly struct Result<T, TError>
{
    private readonly T? _value;
    private readonly TError? _error;

    private Result(T value)
    {
        _value = value;
        _error = default;
        IsError = false;
    }

    private Result(TError error)
    {
        _value = default;
        _error = error;
        IsError = true;
    }

    public bool IsError { get; }

    public bool IsSuccess => !IsError;

    public static implicit operator Result<T, TError>(T value) => new(value);

    public static implicit operator Result<T, TError>(TError error) => new(error);

    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<TError, TResult> onError) =>
        IsSuccess ? onSuccess(_value!) : onError(_error!);

    public async Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onSuccess, Func<TError, Task<TResult>> onError) =>
        IsSuccess ? await onSuccess(_value!) : await onError(_error!);
}
