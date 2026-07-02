using Microsoft.Extensions.Logging;

namespace SharedKernel.Application;

public abstract class AppServiceBase<TRequest, TResponse>(ILogger logger) : IAppService<TRequest, TResponse>
{
    protected readonly ILogger Logger = logger;

    public virtual Task<Result<TResponse, AppError>> HandleAsync(TRequest request, CancellationToken ct) =>
        TryHandleAsync(request, ct);

    protected abstract Task<Result<TResponse, AppError>> TryHandleAsync(TRequest request, CancellationToken ct);

    protected AppError NotFoundError(string title, string details) => new NotFoundError(title, details);

    protected AppError ServiceError(string title, string details) => new ServiceError(title, details);

    protected AppError BusinessRuleError(string title, string details) => new BusinessRuleError(title, details);
}
