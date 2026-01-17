using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace ApiGateway.Filters;

/// <summary>
/// Custom transform provider that implements ITransformProvider interface.
/// This class is used to add custom transformations to YARP proxy requests.
/// 自定義轉換提供者，實現 ITransformProvider 接口。
/// 此類別用於向 YARP 代理請求添加自定義轉換。
/// </summary>
public sealed class CustomTransformProvider : ITransformProvider
{
    /// <summary>
    /// Validate route-specific transform configurations.
    /// This method is called during configuration validation for each route.
    /// 驗證路由特定的轉換配置。
    /// 此方法在每個路由的配置驗證期間被調用。
    /// </summary>
    /// <param name="context">Transform route validation context // 轉換路由驗證上下文</param>
    public void ValidateRoute(TransformRouteValidationContext context)
    {
        // Check all routes for a custom property and validate the associated transform data.
        // 檢查所有路由的自定義屬性並驗證相關的轉換數據。
    }

    /// <summary>
    /// Validate cluster-specific transform configurations.
    /// This method is called during configuration validation for each cluster.
    /// 驗證集群特定的轉換配置。
    /// 此方法在每個集群的配置驗證期間被調用。
    /// </summary>
    /// <param name="context">Transform cluster validation context // 轉換集群驗證上下文</param>
    public void ValidateCluster(TransformClusterValidationContext context)
    {
        // Check all clusters for a custom property and validate the associated transform data.
        // 檢查所有集群的自定義屬性並驗證相關的轉換數據。
    }

    /// <summary>
    /// Apply custom transformations to the request pipeline.
    /// This method adds a request transform that includes the current timestamp in the request headers.
    /// 將自定義轉換應用到請求管道。
    /// 此方法添加一個請求轉換，將當前時間戳包含在請求頭中。
    /// </summary>
    /// <param name="transformBuildContext">Transform builder context // 轉換構建上下文</param>
    public void Apply(TransformBuilderContext transformBuildContext)
    {
        // Add a request transform that includes current timestamp in the request headers
        // 添加一個請求轉換，將當前時間戳包含在請求頭中
        transformBuildContext.AddRequestTransform(transformContext =>
        {
            // Add current local timestamp as a custom header for tracking and debugging
            // 添加當前本地時間戳作為自定義標頭，用於追蹤和調試
            transformContext.ProxyRequest.Headers.Add("x-current-timestamp", DateTimeOffset.Now.ToLocalTime().ToString());
            return default;
        });
    }
}
