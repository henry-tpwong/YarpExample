namespace ApiGateway.LoadBalance;

public class CanaryMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Random rand = new Random();

        if (rand.Next(0, 5) == 0)
        {
            // 如果符合條件，加上標記 Header
            // YARP 的 Route Config 需要設定 Match Header 才能生效
            context.Request.Headers.Append("X-Canary", "true");
        }

        // 繼續執行下一個 Middleware (通常是 YARP 的轉發)
        await next(context);
    }
}