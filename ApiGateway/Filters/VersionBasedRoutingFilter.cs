using Yarp.ReverseProxy.Configuration;

namespace ApiGateway.Filters;

/// <summary>
/// A configuration filter that runs during the YARP configuration loading cycle.
/// It allows for programmatic modification of RouteConfig and ClusterConfig objects
/// after they are read from the source (e.g., appsettings.json) but before they are
/// validated and built into the internal routing table.
/// 一個在 YARP 配置加載週期中運行的配置過濾器。
/// 允許在從源（例如 appsettings.json）讀取 RouteConfig 和 ClusterConfig 對象後，
/// 但在驗證並構建到內部路由表之前，對其進行編程修改。
/// </summary>
/// <remarks>
/// This is NOT a middleware. It does not execute for individual HTTP requests.
/// Do not attempt to access IHttpContextAccessor or request-specific data here.
/// 這不是中間件。它不會為單個 HTTP 請求執行。
/// 不要嘗試在此訪問 IHttpContextAccessor 或請求特定數據。
/// </remarks>
public class VersionBasedRoutingFilter : IProxyConfigFilter
{
    /// <summary>
    /// Configure cluster-specific settings during YARP configuration loading.
    /// 在 YARP 配置加載期間配置集群特定的設置。
    /// </summary>
    /// <param name="cluster">Cluster configuration object // 集群配置對象</param>
    /// <param name="cancel">Cancellation token // 取消令牌</param>
    /// <returns>Modified or original cluster configuration // 修改後或原始的集群配置</returns>
    public ValueTask<ClusterConfig> ConfigureClusterAsync(ClusterConfig cluster, CancellationToken cancel)
    {
        // This example does not need to modify cluster configuration, return directly
        // 此例子不需要修改集群配置，直接返回
        return new ValueTask<ClusterConfig>(cluster);
    }

    /// <summary>
    /// Configure route-specific settings during YARP configuration loading.
    /// Validates PathRemovePrefix transforms to ensure they are properly configured.
    /// 在 YARP 配置加載期間配置路由特定的設置。
    /// 驗證 PathRemovePrefix 轉換以確保它們正確配置。
    /// </summary>
    /// <param name="route">Route configuration object // 路由配置對象</param>
    /// <param name="cluster">Cluster configuration (may be null) // 集群配置（可能為空）</param>
    /// <param name="cancel">Cancellation token // 取消令牌</param>
    /// <returns>Modified or original route configuration // 修改後或原始的路由配置</returns>
    public ValueTask<RouteConfig> ConfigureRouteAsync(RouteConfig route, ClusterConfig? cluster, CancellationToken cancel)
    {
        // Check if there are any transforms configured for this route
        // 檢查此路由是否配置了任何轉換
        if (route.Transforms != null)
        {
            foreach (var transform in route.Transforms)
            {
                // Check if this transform contains PathRemovePrefix
                // 檢查此轉換是否包含 PathRemovePrefix
                if (transform.ContainsKey("PathRemovePrefix"))
                {
                    var prefix = transform["PathRemovePrefix"];

                    // Add your validation logic here
                    // For example: ensure the prefix is not empty, or must start with /
                    // 在這裡加入你的驗證邏輯
                    // 例如：確保前綴不是空的，或者必須以 / 開頭
                    if (string.IsNullOrEmpty(prefix))
                    {
                        throw new ArgumentException($"Route '{route.RouteId}' has an empty PathRemovePrefix.");
                    }

                    if (!prefix.StartsWith('/'))
                    {
                        throw new ArgumentException($"PathRemovePrefix of Route '{route.RouteId}' must be start with /.");
                    }

                    // Log the configuration check for debugging purposes
                    // 記錄配置檢查以便調試
                    Console.WriteLine($"[Config Check] Route '{route.RouteId}' will remove prefix: {prefix}");
                }
            }
        }

        return new ValueTask<RouteConfig>(route);
    }
}