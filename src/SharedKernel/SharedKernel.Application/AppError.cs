namespace SharedKernel.Application;

public abstract record AppError(string Title, string Details);

public record BusinessRuleError(string Title, string Details) : AppError(Title, Details);

public record NotFoundError(string Title, string Details) : AppError(Title, Details);

public record RequestCancelled(string Title, string Details) : AppError(Title, Details)
{
    public static readonly RequestCancelled Default = new("Operation cancelled", "The operation was cancelled");
}

public record ServiceError(string Title, string Details) : AppError(Title, Details)
{
    public static readonly ServiceError Default = new("An internal error occurred", "An internal error occurred");
}
