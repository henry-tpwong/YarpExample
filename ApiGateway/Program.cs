using ApiGateway.Extensions;
using ApiGateway.Filters;
using ApiGateway.HttpClientFactory;
using ApiGateway.LoadBalance;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Threading.RateLimiting;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Register custom HTTP client factory for forwarder
// 注冊自定義轉發器HTTP客戶端工廠
builder.Services.AddSingleton<IForwarderHttpClientFactory, CustomForwarderHttpClientFactory>();

// Configure OpenTelemetry and OTLP (OpenTelemetry Protocol) for distributed tracing
// 配置OpenTelemetry和OTLP（OpenTelemetry協議）用於分布式追蹤
const string serviceName = "yarpProxy";
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("Yarp.ReverseProxy")
        .AddOtlpExporter()
    );

// Configure output cache for response caching
// 配置輸出緩存用於響應緩存
builder.Services.AddOutputCache(options =>
{
    options.MaximumBodySize = 1024 * 1024;
    options.AddPolicy("StudentApiCachePolicy", policyBuilder =>
        policyBuilder
            // Set cache expiration time
            // 設置緩存過期時間
            .Expire(TimeSpan.FromSeconds(30))
            // Cache different copies based on all query strings
            // 根據所有查詢字符串不同而緩存不同副本
            .SetVaryByQuery("*")
            // Vary by Authorization header
            // 根據Authorization頭部變化
            .SetVaryByHeader("Authorization")
            // Vary by API version header
            // 根據API版本頭部變化
            .SetVaryByHeader("x-api-version")
            // Vary by canary header
            // 根據金絲雀頭部變化
            .SetVaryByHeader("X-Canary")
            // Tag for cache invalidation
            // 緩存失效標簽
            .Tag("student")); 
});

// Add JWT authentication and authorization policies
// 添加JWT認證和授權策略
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("jwtAuthorizationPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
    });
});

// Configure rate limiting for API traffic control
// 配置速率限制用於API流量控制
builder.Services.AddRateLimiter(options =>
{
    // ============================================
    // Key Notes on How This Works with YARP:
    // ============================================
    // 1. This limiter acts as a global "traffic valve" for the gateway when enabled via `app.UseRateLimiter()`.
    // 2. By default, clients are distinguished by their IP address.
    // 3. Applied Behavior:
    //    - The first 4 requests in any 12-second window pass through immediately.
    //    - Requests 5 and 6 (if they arrive before the window resets) are queued and processed in FIFO order once the next window begins.
    //    - Request 7 and beyond (if the queue is full) are **immediately rejected with HTTP 503**.
    // 4. This protects both the YARP gateway itself and, indirectly, all backend services routed through it from being overwhelmed by excessive traffic from a single client.
    // ============================================
    // YARP網關中速率限制的關鍵說明：
    // ============================================
    // 1. 當通過`app.UseRateLimiter()`啟用時，此限制器充當網關的全局"流量閥門"。
    // 2. 默認情況下，客戶端通過其IP地址進行區分。
    // 3. 應用行為：
    //    - 在任何12秒窗口內的前4個請求立即通過。
    //    - 第5和第6個請求（如果它們在窗口重置之前到達）將被排隊，並在下一個窗口開始時按FIFO順序處理。
    //    - 第7個及以後的請求（如果隊列已滿）將**立即被拒絕並返回HTTP 503**。
    // 4. 這保護了YARP網關本身，並間接保護了所有通過它路由的後端服務，避免被單個客戶端的過量流量淹沒。
    options.AddFixedWindowLimiter("StudentApiRateLimitPolicy", opt =>
    {
        // The maximum number of requests allowed within a single time window (defined by `Window`).
        // This is the core parameter for throttling traffic.
        // 在單個時間窗口（由`Window`定義）內允許的最大請求數。
        // 這是節流流量的核心參數。
        opt.PermitLimit = 4;
        // Defines the length of the time window as 12 seconds.
        // Request counters reset every 12 seconds. For example, a maximum of 4 requests are allowed in any rolling 12-second period.
        // 將時間窗口的長度定義為12秒。
        // 請求計數器每12秒重置一次。例如，在任何滾動的12秒期間最多允許4個請求。
        opt.Window = TimeSpan.FromSeconds(12);
        // When the number of requests exceeds `PermitLimit` but has not reached `QueueLimit`,
        // requests will be placed in a queue for later processing.
        // This setting specifies that the queue follows a First-In-First-Out (FIFO) order.
        // 當請求數量超過`PermitLimit`但尚未達到`QueueLimit`時，
        // 請求將被放入隊列以供稍後處理。
        // 此設置指定隊列遵循先進先出（FIFO）順序。
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        // Sets the maximum number of requests allowed to wait in the queue to 2.
        // When the current window is full (4 requests) and the queue is also full (2 requests),
        // any subsequent requests will be immediately rejected (with an HTTP 503 status code).
        // Setting this to 0 means requests exceeding `PermitLimit` are rejected immediately without queuing.
        // 設置允許在隊列中等待的最大請求數為2。
        // 當當前窗口已滿（4個請求）且隊列也已滿（2個請求）時，
        // 任何後續請求將立即被拒絕（返回HTTP 503狀態碼）。
        // 將此設置為0意味著超過`PermitLimit`的請求將立即被拒絕，無需排隊。
        opt.QueueLimit = 2;
    });
});

// Add the reverse proxy capability to the server
// 向服務器添加反向代理功能
builder.Services.AddReverseProxy()
    // Initialize the reverse proxy from the "ReverseProxy" section of configuration
    // 從配置的"ReverseProxy"部分初始化反向代理
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms<CustomTransformProvider>()
    .AddTransforms(builder =>
    {
        //builder.AddRequestTransforms();
        //builder.AddResponseTransforms();
        builder.AddRequestTransform(transformContext =>
        {
            // =========================================================================================
            // YARP Transform Core Concepts: HttpContext vs ProxyRequest
            // =========================================================================================
            // -----------------------------------------------------------------------------------------
            // 1. transformContext.HttpContext (Source)
            // -----------------------------------------------------------------------------------------
            // [Definition]: Represents the "original request" sent by the Client (browser/app) to the YARP server.
            // [Usage]: Primarily used for "reading". Used for logic decisions, such as checking the Client's IP, cookies, or original path.
            // [Consequences of modification]:
            //    - If you modify headers here, it's mainly for other Middleware within YARP to see.
            //    - Although YARP attempts to copy headers from here to ProxyRequest, if the copying has already occurred,
            //       modifications here may not be passed to the backend.
            // [Recommendation]: Do not modify it unless to affect YARP's own logging or authorization logic.
            // Example: Read the Client's original header for decision making
            // =========================================================================================
            // YARP轉換核心概念：HttpContext vs ProxyRequest
            // =========================================================================================
            // -----------------------------------------------------------------------------------------
            // 1. transformContext.HttpContext (Source / 來源)
            // -----------------------------------------------------------------------------------------
            // [定義]: 代表客戶端（瀏覽器/應用）發送給YARP服務器的"原始請求"。
            // [用途]: 主要用於"讀取"。用於邏輯決策，例如檢查客戶端的IP、Cookie或原始路徑。
            // [修改後果]:
            //    - 如果在此處修改標頭，主要是為了讓YARP內部的其他中間件看到。
            //    - 雖然YARP嘗試將此處的標頭複制到ProxyRequest，但如果複制已經發生，
            //       此處的修改可能不會傳遞給後端。
            // [建議]: 除非為了影響YARP自身的日志記錄或授權邏輯，否則不要修改它。
            // 示例：讀取客戶端的原始標頭以進行決策
            var clientToken = transformContext.HttpContext.Request.Headers.Authorization;

            // -----------------------------------------------------------------------------------------
            // 2. transformContext.ProxyRequest (Destination)
            // -----------------------------------------------------------------------------------------
            // [Definition]: Represents the "forwarded request" that YARP is about to send to the backend service.
            // [Usage]: Primarily used for "writing". This is the correct location for implementing Request Transformation.
            // [Consequences of modification]:
            //    - Adding, modifying, or deleting headers here will be directly received by the backend API with the changes.
            //    - This is the HttpRequestMessage object about to be sent out.
            // [Recommendation]: All data to be passed to the backend (such as Trace ID, custom headers, rewritten paths) should be operated here.
            // Example: Safely add a header for the backend (operating on ProxyRequest)
            // -----------------------------------------------------------------------------------------
            // 2. transformContext.ProxyRequest (Destination / 目標)
            // -----------------------------------------------------------------------------------------
            // [定義]: 代表YARP即將發送給後端服務的"轉發請求"。
            // [用途]: 主要用於"寫入"。這是實現請求轉換的正確位置。
            // [修改後果]:
            //    - 在此處添加、修改或刪除標頭，後端API將直接收到更改後的結果。
            //    - 這是即將發出的HttpRequestMessage對象。
            // [建議]: 所有要傳遞給後端的數據（如Trace ID、自定義標頭、重寫路徑）都應在此處操作。
            // 示例：安全地為後端添加標頭（操作ProxyRequest）
            transformContext.ProxyRequest.Headers.Add("x-custom-transform-request-header", "transformer-request-header");
            return ValueTask.CompletedTask;
        });
        builder.AddResponseTransform(transformContext =>
        {
            transformContext.HttpContext.Response.Headers["x-custom-transform-repsonse-header"] = "transformer-response-header";
            return ValueTask.CompletedTask;
        });
    })
    .AddConfigFilter<VersionBasedRoutingFilter>();

var app = builder.Build();

// Use custom middleware for canary deployment routing
// 使用自定義中間件進行金絲雀部署路由
app.UseMiddleware<CanaryMiddleware>();

app.UseRouting();

// Enable rate limiting middleware
// 啟用速率限制中間件
app.UseRateLimiter();

// Enable authentication and authorization middleware
// 啟用認證和授權中間件
app.UseAuthentication();
app.UseAuthorization();

// Enable output cache middleware
// 啟用輸出緩存中間件
app.UseOutputCache();

// Configure reverse proxy pipeline with session affinity and load balancing
// 配置具有會話親和性和負載均衡的反向代理管道
app.MapReverseProxy(proxyPipeline =>
{
    // YARP Load Balancer vs Session Affinity
    // -------------------------------------
    // 1. Load Balancer (per-request decision)
    //    - Runs for every request.
    //    - Chooses a destination inside a cluster using a policy
    //      such as Random, RoundRobin, PowerOfTwoChoices, etc.
    //    - Has no memory of previous requests; each request can go
    //      to a different destination for better overall distribution.
    // 2. Session Affinity (per-user/session decision)
    //    - Sits on top of the load balancer.
    //    - The *first* request uses the load balancer to pick a destination,
    //      then YARP issues a cookie/header that "pins" this user to that destination.
    //    - Subsequent requests from the same user are routed to the same
    //      destination as long as it remains healthy; only when it fails
    //      does YARP fall back to the load balancer to choose a new one.
    // In short:
    // - Load Balancer: balances traffic across all destinations.
    // - Session Affinity: trades some balancing fairness to keep the same
    //   user on the same destination for consistent in-memory state.
    // YARP負載均衡器與會話親和性
    // -------------------------------------
    // 1. 負載均衡器（每個請求的決策）
    //    - 為每個請求運行。
    //    - 使用策略選擇集群內的目標
    //      例如隨機、輪詢、最小連接數等。
    //    - 不記憶先前的請求；每個請求可以
    //      去往不同的目標以實現更好的整體分布。
    // 2. 會話親和性（每個用戶/會話的決策）
    //    - 位於負載均衡器之上。
    //    - *第一個*請求使用負載均衡器選擇目標，
    //      然後YARP發出一個cookie/標頭，將該用戶"固定"到該目標。
    //    - 來自同一用戶的後續請求被路由到相同的
    //      目標，只要它保持健康；只有當它失敗時
    //      YARP才會回退到負載均衡器選擇新目標。
    // 簡而言之：
    // - 負載均衡器：在所有目標之間平衡流量。
    // - 會話親和性：犧牲一些平衡公平性以保持相同的
    //   用戶在同一目標上，以實現一致的內存狀態。
    proxyPipeline.UseSessionAffinity();
    proxyPipeline.UseLoadBalancing();
});

// Alternative configuration for session affinity with HashCookie strategy (commented out)
// 使用HashCookie策略的會話親和性的替代配置（已注釋掉）
//app.MapReverseProxy(proxyPipeline =>
//{
//    // 🔐 Enables HashCookie Session Affinity: A hashed backend ID is stored in a client cookie.
//    //    Ensures subsequent requests from the same client are routed to the same backend server.
//    //    The cookie is `Secure` (HTTPS-only) and `HttpOnly` for security.
//    //    Works by: 1) Hashing selected destination ID -> Set-Cookie, 2) Reading Cookie hash -> route to matched destination.
//    // 🔐 啟用HashCookie會話親和性：哈希後的後端ID存儲在客戶端cookie中。
//    //    確保來自同一客戶端的後續請求被路由到相同的後端服務器。
//    //    cookie是`Secure`（僅HTTPS）和`HttpOnly`以確保安全。
//    //    工作原理：1) 哈希選定的目標ID -> Set-Cookie，2) 讀取Cookie哈希 -> 路由到匹配的目標。
//    proxyPipeline.UseSessionAffinity();
//    proxyPipeline.UseLoadBalancing();
//});

app.Run();
