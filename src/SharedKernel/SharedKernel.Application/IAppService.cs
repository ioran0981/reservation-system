namespace SharedKernel.Application;

public interface IAppService<in TRequest, TResponse>
{
    Task<Result<TResponse, AppError>> HandleAsync(TRequest request, CancellationToken ct);
}
