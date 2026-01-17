using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentApi.Models;

namespace StudentApi.Filters;

public class ApiVersionFilter(IConfiguration configuration) : IActionFilter, IResultFilter
{
    private readonly string _version = configuration.GetValue<string>("version-control") ?? "";
    private string GetVersionFromRequest(ActionExecutingContext context)
    {
        return _version;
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
                var version = context.HttpContext.Items["ApiVersion"] as string ?? _version;
                apiResponse.Version = version;
            }
            else if (objectResult.Value?.GetType().IsGenericType == true &&
                     objectResult.Value.GetType().GetGenericTypeDefinition() == typeof(ApiResponse<>))
            {
                // Generic ApiResponse<T> 
                // 泛型ApiResponse<T>
                dynamic dynamicValue = objectResult.Value;
                var version = context.HttpContext.Items["ApiVersion"] as string ?? _version;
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
