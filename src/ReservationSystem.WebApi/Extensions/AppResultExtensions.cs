using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Application;

namespace ReservationSystem.WebApi.Extensions;

public static class AppResultExtensions
{
    public static IActionResult MapHttpError(this ControllerBase controller, AppError error) =>
        controller.Problem(
            detail: error.Details,
            instance: controller.HttpContext.Request.Path,
            statusCode: error switch
            {
                BusinessRuleError => StatusCodes.Status403Forbidden,
                NotFoundError => StatusCodes.Status404NotFound,
                RequestCancelled => StatusCodes.Status499ClientClosedRequest,
                _ => StatusCodes.Status500InternalServerError,
            },
            title: error.Title,
            type: error switch
            {
                BusinessRuleError => "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.4",
                NotFoundError => "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.5",
                _ => "https://datatracker.ietf.org/doc/html/rfc9110#section-15.6.1",
            });
}
