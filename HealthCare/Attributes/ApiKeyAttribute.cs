using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HealthCare.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        private const string ApiKeyHeaderName = "X-Api-Key";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var apiKey = configuration["Jwt:Key"];

            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    Code = "API_KEY_MISSING",
                    Message = "API Key is missing"
                });
                return;
            }

            if (!string.Equals(extractedApiKey, apiKey))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    Code = "API_KEY_INVALID",
                    Message = "Invalid API Key"
                });
                return;
            }

            await next();
        }
    }
}

