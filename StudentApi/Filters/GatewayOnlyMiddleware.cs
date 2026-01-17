namespace StudentApi.Filters;

public sealed class GatewayOnlyMiddleware(RequestDelegate next, IConfiguration configuration)
{
    // Paths excluded from gateway token validation (e.g., health check endpoints)
    // 不需要網關令牌驗證的路徑（例如：健康檢查端點）
    private static readonly string[] ExcludePath =
    [
        "healthcheck",
    ];

    // Expected token value from configuration for gateway authentication
    // 從配置中獲取的網關認證預期令牌值
    private readonly string _expectedToken = configuration["InternalGatewayToken"]
            ?? throw new InvalidOperationException("InternalGatewayToken not configured in backend.");

    public async Task InvokeAsync(HttpContext context)
    {
        // If the path is not excluded and gateway token is invalid, return 403 Forbidden
        // 如果路徑不是排除路徑且網關令牌無效，返回 403 禁止訪問
        if (!IsExcludePath(context) && IsInvalidGatewayToken(context))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Forbidden: requests must go through gateway.");
            return;
        }

        await next(context);
    }

    // Check if the current request path is in the excluded list
    // 檢查當前請求路徑是否在排除列表中
    private static bool IsExcludePath(HttpContext context)
    {
        if (string.IsNullOrEmpty(context.Request.Path.Value))
        {
            return true;
        }
        return ExcludePath.Any(c => context.Request.Path.Value.Contains(c));
    }

    // Validate the gateway token from request headers
    // 驗證請求標頭中的網關令牌
    private bool IsInvalidGatewayToken(HttpContext context)
    {
        return !context.Request.Headers.TryGetValue("X-Internal-Gateway-Token", out var token) ||
            token.Count == 0 ||
            !string.Equals(token.ToString(), _expectedToken, StringComparison.Ordinal);
    }
}