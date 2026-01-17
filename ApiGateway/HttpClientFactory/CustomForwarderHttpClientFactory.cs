using System.Diagnostics;
using System.Net;
using Yarp.ReverseProxy.Forwarder;

namespace ApiGateway.HttpClientFactory;

// same as the config HttpClient and HttpRequest
// 與配置中的HttpClient和HttpRequest相同
public class CustomForwarderHttpClientFactory : IForwarderHttpClientFactory
{
    public HttpMessageInvoker CreateClient(ForwarderHttpClientContext context)
    {
        var handler = new SocketsHttpHandler
        {
            UseProxy = false,
            AllowAutoRedirect = false,
            AutomaticDecompression = DecompressionMethods.None,
            UseCookies = false,
            EnableMultipleHttp2Connections = true,
            ActivityHeadersPropagator = new ReverseProxyPropagator(DistributedContextPropagator.Current),
            ConnectTimeout = TimeSpan.FromSeconds(90)
        };

        return new HttpMessageInvoker(handler, disposeHandler: true);
    }
}