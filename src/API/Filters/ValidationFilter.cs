using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProductsAPI.Application.DTOs.Common;

namespace ProductsAPI.API.Filters;

public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(ms => ms.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            var response = ApiResponseDto<object>.FailureResult("Validation failed.", errors);
            context.Result = new UnprocessableEntityObjectResult(response);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
