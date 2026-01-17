using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using CourseApi.Models;

namespace CourseApi.Filters;

public class ApiVersionFilter : IActionFilter, IResultFilter
{
    private static string GetVersionFromRequest(ActionExecutingContext context)
    {
        var request = context.HttpContext.Request;
        if (request.Headers.TryGetValue("x-api-version", out var versionHeader))
        {
            var versionValue = versionHeader.ToString();
            return versionValue == "v2" ? "v2 (new version)" : $"{versionValue} (old version)";
        }
        return "(old version)";
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        // Save version information to HttpContext.Items for use elsewhere 
        // 保存版本信息到HttpContext.Items，以便其他地方使用
        var version = GetVersionFromRequest(context);
        context.HttpContext.Items["ApiVersion"] = version;
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Nothing needs to be done here 
        // 不需要在這裡做什麼
    }

    public void OnResultExecuting(ResultExecutingContext context)
    {
        // Before returning the result, set the Version property of ApiResponse 
        // 在結果返回前，設置ApiResponse的Version屬性
        if (context.Result is ObjectResult objectResult)
        {
            if (objectResult.Value is ApiResponse apiResponse)
            {
                // Non-generic ApiResponse 
                // 非泛型ApiResponse
                var version = context.HttpContext.Items["ApiVersion"] as string ?? "(old version)";
                apiResponse.Version = version;
            }
            else if (objectResult.Value?.GetType().IsGenericType == true &&
                     objectResult.Value.GetType().GetGenericTypeDefinition() == typeof(ApiResponse<>))
            {
                // Generic ApiResponse<T> 
                // 泛型ApiResponse<T>
                dynamic dynamicValue = objectResult.Value;
                var version = context.HttpContext.Items["ApiVersion"] as string ?? "(old version)";
                dynamicValue.Version = version;
            }
        }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        // Nothing needs to be done here 
        // 不需要在這裡做什麼
    }
}
