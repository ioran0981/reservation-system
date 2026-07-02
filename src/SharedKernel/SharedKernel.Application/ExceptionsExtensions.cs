using Microsoft.Extensions.Logging;
using SharedKernel.Domain;

namespace SharedKernel.Application;

public static class ExceptionsExtensions
{
    public static AppError ToAppError(this Exception ex, ILogger logger)
    {
        logger.LogError(ex, "Unhandled exception mapped to AppError");

        return ex switch
        {
            DomainRuleException dr => new BusinessRuleError(dr.Title, dr.Message),
            OperationCanceledException => RequestCancelled.Default,
            _ => ServiceError.Default,
        };
    }
}
