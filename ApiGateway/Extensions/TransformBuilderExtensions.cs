using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace ApiGateway.Extensions;

public static class TransformBuilderExtensions
{
    public static TransformBuilderContext AddRequestTransforms(this TransformBuilderContext transformBuilderContext)
    {
        transformBuilderContext
            // This will prefix the request path with the given value.
            // /request/path becomes /prefix/request/path
            .AddPathPrefix(prefix: "/prefix")
            // Modifies the request path removing a prefix value
            // /prefix/request/path becomes /request/path
            // /prefix2/request/path is not modified
            .AddPathRemovePrefix(prefix: "/prefix")
            // Replaces the request path with the specified value
            // /request/path becomes /newpath
            .AddPathSet(path: "/newpath")
            // Replaces the request path using a pattern template
            /*
            * YARP Route Matching and Path Rewriting Example
            * ====================================================
            * Objective: Demonstrate route parameter extraction and path pattern rewriting.
            *
            * Step-by-Step Breakdown:
            * 1. [Route Definition] Template: /api/{plugin}/stuff/{**remainder}
            * 2. [Incoming Request] Path:    /api/v1/stuff/more/stuff
            * 3. [Parameter Extraction]
            *    - `plugin`   : "v1"          // Captures the value from the `{plugin}` segment
            *    - `remainder`: "more/stuff"  // The wildcard `{**remainder}` captures the remaining path
            * 4. [Rewrite Rule] Pattern:      /my/{plugin}/api/{**remainder}
            * 5. [Final Result] Path:         /my/v1/api/more/stuff
            *
            * Key Point: The wildcard parameter `{**remainder}` matches and captures everything after "/stuff/".
            * ====================================================
            */
            .AddPathRouteValues(pattern: new PathString("/my/{plugin}/api/{**remainder}"))
            // Adds or replaces parameters in the request query string
            /*
            * YARP Query String Parameter Transformation Example
            * ============================================================
            * Objective: Demonstrates appending a new key-value pair to an existing query string.
            *
            * Step-by-Step Transformation:
            * 1. [Original Query String]:   ?a=b
            * 2. [Transformation Config]:
            *    - QueryValueParameter: "foo"      // The *key* for the new parameter
            *    - Append:              "remainder" // The *value* for the new parameter
            * 3. [Final Query String]:     ?a=b&foo=remainder
            *
            * Key Behavior: The `Append` action for `QueryValueParameter` adds the new parameter
            * (`foo=remainder`) to the existing query string without removing the original
            * parameters (`a=b`). The parameters are concatenated using the '&' separator.
            * ============================================================
            */
            .AddQueryValue(queryKey: "foo", value: "remainder", append: true)
            // Adds or replaces a query string parameter with a value from the route configuration
            /*
            * YARP Query String Parameter from Route Value Example
            * ============================================================
            * Objective: Demonstrates adding a query string parameter where the value
            *            is dynamically taken from a matched route parameter.
            *
            * Step-by-Step Transformation:
            * 1. [Route Definition]:        /api/{*remainder}
            * 2. [Incoming Request Path]:   /api/more/stuff
            * 3. [Route Parameter Captured]:
            *    - `remainder`: "more/stuff" // The wildcard route captures the path.
            * 4. [Transformation Config]:
            *    - QueryRouteParameter: "foo"     // The *key* for the new query parameter.
            *    - Append:             "remainder" // The *value source*: the name of the route parameter.
            * 5. [Final Result]:         ?foo=more/stuff
            *
            * Key Behavior: The `QueryRouteParameter` transformation with `Append` uses the
            * *value* of the specified route parameter (`remainder`), not the literal string
            * "remainder". It dynamically populates the query string key (`foo`) with the
            * captured route value (`more/stuff`).
            * ============================================================
            */
            .AddQueryRouteValue(queryKey: "foo", routeValueKey: "remainder", append: true)
            // Removes the specified parameter from the request query string
            /*
            * YARP Query String Parameter Removal Example
            * ============================================================
            * Objective: Demonstrates removing a specific parameter from the query string.
            *
            * Step-by-Step Transformation:
            * 1. [Original Request with Query String]: ?a=b&foo=c
            * 2. [Transformation Config]:
            *    - QueryRemoveParameter: "foo" // The *key* of the parameter to remove.
            * 3. [Final Result]:               ?a=b
            *
            * Key Behavior: The `QueryRemoveParameter` transformation removes ONLY the
            * specified query parameter (`foo`) and its associated value (`c`) from the
            * query string. All other parameters (like `a=b`) remain unchanged.
            * ============================================================
            */
            .AddQueryRemoveKey(queryKey: "foo")
            // Changes the http method used in the request
            // This will change PUT requests to POST.
            .AddHttpMethodChange(fromHttpMethod: HttpMethods.Put, toHttpMethod: HttpMethods.Post)
            // Specifies if the incoming request Host header should be copied to the proxy request
            // This specifies if the incoming request Host header should be copied to the proxy request.
            // This setting is disabled by default and can be enabled by configuring the transform with a true value.
            // Transforms that directly reference the Host header will override this transform.
            .AddOriginalHost(true)
            // Adds or replaces request headers
            // This sets or appends the value for the named header. Set replaces any existing header.
            // Append adds an additional header with the given value.
            // Note: setting "" as a header value is not recommended and can cause an undefined behavior.
            .AddRequestHeader(headerName: "MyHeader", value: "MyValue", append: false)
            // Adds or replaces a header with a value from the route configuration
            /*
            * YARP Code-Based Request Header from Route Value Example
            * ============================================================
            * This code configures a transform that sets or appends a request header
            * using a value extracted from a matching route parameter.
            *
            * Expected Behavior per Request:
            * 1. [Route Definition]:        /api/sample/{**key}
            * 2. [Incoming Request]:        /api/sample/myValue123
            * 3. [Route Value Captured]:    `key` = "myValue123"
            * 4. [Header Operation]:        Since 'append' is FALSE (Set mode), the transform will:
            *                               - REPLACE any existing 'MyHeader' with the new value.
            *                               - If no 'MyHeader' exists, it will CREATE one.
            * 5. [Final Request Header]:    MyHeader: myValue123
            *
            * Key Difference from Append Mode:
            * If `append: true` was set, and a 'MyHeader' already existed with value "original",
            * the result would be TWO headers: `MyHeader: original` and `MyHeader: myValue123`.
            * ============================================================
            */
            .AddRequestHeaderRouteValue(headerName: "MyHeader", routeValueKey: "key", append: false)
            // Removes request headers
            .AddRequestHeaderRemove(headerName: "MyHeader")
            // YARP copies most request headers to the proxy request by default (see RequestHeadersCopy).
            // Some security models only allow specific headers to be proxied.
            // This transform disables RequestHeadersCopy and only copies the given headers.
            // Other transforms that modify or append to existing headers may be affected if not included in the allow list.
            .AddRequestHeadersAllowed("Header1", "header2")
            // please goto http://localhost:7000/gateway/api/students/debug/headers for checking result
            /*
              * Configures YARP to forward X-Forwarded-* headers, passing original client connection information to the destination server.
              * These headers are crucial for the destination server to perform security audits, logging, and to correctly generate links and redirects.
              * 
              * 【Configuration Details】
              * The following code explicitly specifies the action mode for each header:
              * 
              * | Configuration Method         | Resulting Header     | Value Source                                 | Current Action |
              * |------------------------------|----------------------|---------------------------------------------|----------------|
              * | .AddXForwardedFor(...)       | X-Forwarded-For      | Previous caller's IP address                | Append         |
              * |                              |                      | (HttpContext.Connection.RemoteIpAddress)    |                |
              * | .AddXForwardedHost(...)      | X-Forwarded-Host     | Original request's Host header value        | Append         |
              * |                              |                      | (Punycode encoded)                          |                |
              * | .AddXForwardedProto(...)     | X-Forwarded-Proto    | Original request's scheme                   | Append         |
              * |                              |                      | (HttpContext.Request.Scheme)                |                |
              * | .AddXForwardedPrefix(...)    | X-Forwarded-Prefix   | Original request's PathBase                 | Append         |
              * |                              |                      | (Percent-encoded URI format)                |                |
              * 
              * 【Action Mode Explanation】
              * 
              * • Set:    Sets (or adds) the header. If the corresponding value is unavailable
              *           (e.g., RemoteIpAddress is null), any existing header of the same name
              *           will be removed to prevent spoofing.
              * • Append: Appends the value to an existing header. When a request passes through
              *           multiple proxies, this mode creates a list of values.
              * • Remove: Removes the specified header.
              * • Off:    Completely disables the transformation for this header.
              * 
              * 【Important Notes】
              * 
              * 1. Default Behavior: The X-Forwarded transformation is enabled by default,
              *    even if not explicitly specified in the route configuration
              *    (equivalent to .AddXForwarded(ForwardedTransformActions.Set)).
              * 2. Overriding Defaults: The explicit .AddXForwardedXXX calls above will
              *    override any global or route-specific default settings.
              * 3. Security Note: When using `Set` mode, if the value cannot be obtained
              *    (e.g., IP is null), the framework will proactively remove any existing
              *    header with the same name. This design prevents header spoofing.
              * 4. Standardization: `X-Forwarded-*` headers are not an official standard,
              *    and implementations vary. Ensure your destination server supports them.
              */
            .AddXForwarded(ForwardedTransformActions.Set)
                .AddXForwardedFor(headerName: "X-Forwarded-For", ForwardedTransformActions.Append)
                .AddXForwardedHost(headerName: "X-Forwarded-Host", ForwardedTransformActions.Append)
                .AddXForwardedProto(headerName: "X-Forwarded-Proto", ForwardedTransformActions.Append)
                .AddXForwardedPrefix(headerName: "X-Forwarded-Prefix", ForwardedTransformActions.Append)
            // Forwarded: proto=https;host="localhost:5001";for="[::1]:20173";by=_YQuN68tm6
            /*
             * Configures YARP to generate the standardized `Forwarded` header (RFC 7239) for proxy requests.
             * This header consolidates client and connection information (similar to X-Forwarded-*) into a single,
             * standardized format, making it the preferred choice for modern proxy chains.
             *
             * 【Configuration Details】
             * The following call configures the generation of the `Forwarded` header with specific parameters:
             * 
             * | Parameter     | Value                 | Description                                                                 |
             * |---------------|-----------------------|-----------------------------------------------------------------------------|
             * | `useHost`     | `true`                | Includes the `host` component from the original request's `Host` header.    |
             * | `useProto`    | `true`                | Includes the `proto` component (http/https) from `HttpContext.Request.Scheme`.|
             * | `forFormat`   | `NodeFormat.IpAndPort`| Formats the `for` component (prior caller) as `"IP:port"`.                 |
             * | `byFormat`    | `NodeFormat.Random`   | Sets the `by` component (this proxy) to an opaque random identifier.        |
             * | `action`      | `Append`              | Action applied if a `Forwarded` header already exists (see below).          |
             *
             * 【Action Mode Explanation】
             * • Append: Appends this proxy's information to an existing `Forwarded` header value.
             * • Set:    Replaces any existing `Forwarded` header with a new one from this proxy.
             * • Remove: Removes any existing `Forwarded` header.
             * • Off:    Disables this transform entirely.
             *
             * 【Component Value Sources】
             * | Component | Value Source (if enabled)                                                |
             * |-----------|--------------------------------------------------------------------------|
             * | `host`    | Original request's `Host` header (Punycode encoded).                     |
             * | `proto`   | `HttpContext.Request.Scheme` (e.g., "http", "https").                   |
             * | `for`     | Client's IP/Port: `HttpContext.Connection.RemoteIpAddress:RemotePort`.   |
             * | `by`      | Proxy's IP/Port or Identifier: Based on `byFormat` parameter.            |
             *
             * 【Important Notes】
             * 1. Standard vs. Non-Standard: The `Forwarded` header (RFC 7239) is the official
             *    standard. Enabling this transform will *automatically disable* the default
             *    `X-Forwarded-*` transforms to avoid redundant information.
             * 2. Explicit `X-Forwarded` Use: You can still explicitly add `.AddXForwarded...`
             *    transforms if your destination server requires both header formats.
             * 3. NodeFormat Options: Defines how the `for` and `by` node identifiers are formatted.
             *    Common options are `IpAndPort`, `Ip` (port omitted), or `Random`/`Unknown`
             *    (for privacy or when the address is unavailable).
             * 4. Action Security: If `action` is "Set" and a required value (like client IP) is
             *    unavailable, any existing `Forwarded` header is removed to prevent spoofing.
             */
            .AddForwarded(useHost: true, useProto: true, forFormat: NodeFormat.IpAndPort, byFormat: NodeFormat.Random, action: ForwardedTransformActions.Append);
        // This sets if all incoming request headers are copied to the proxy request.
        // // This setting is enabled by default and can by disabled by configuring the transform with a false value.
        // Transforms that reference specific headers will still be run if this is disabled.
        transformBuilderContext.CopyRequestHeaders = false;
        return transformBuilderContext;
    }

    public static TransformBuilderContext AddResponseTransforms(this TransformBuilderContext transformBuilderContext)
    {
        transformBuilderContext
            // Adds or replaces response headers
            // This sets or appends the value for the named response header. Set replaces any existing header.
            // When specifies if the response header should be included for all, successful, or failure responses.
            // Any response with a status code less than 400 is considered a success.
            .AddResponseHeader(headerName: "HeaderName", value: "value", append: true, condition: ResponseCondition.Success)
            // Removes response headers
            .AddResponseHeaderRemove(headerName: "HeaderName", ResponseCondition.Success)
            // YARP copies most response headers from the proxy response by default (see ResponseHeadersCopy).
            // Some security models only allow specific headers to be proxied. This transform disables ResponseHeadersCopy and only copies the given headers.
            // Other transforms that modify or append to existing headers may be affected if not included in the allow list.
            .AddResponseHeadersAllowed("Header1", "header2")
            // Adds or replaces trailing response headers
            .AddResponseTrailer(headerName: "HeaderName", value: "value", append: true, ResponseCondition.Success)
            // Removes trailing response headers
            .AddResponseTrailerRemove(headerName: "HeaderName", ResponseCondition.Success)
            // YARP copies most response trailers from the proxy response by default (see ResponseTrailersCopy).
            // Some security models only allow specific headers to be proxied. This transform disables ResponseTrailersCopy and only copies the given headers.
            // Other transforms that modify or append to existing headers may be affected if not included in the allow list.
            .AddResponseTrailersAllowed("Header1", "header2");
        // Sets whether destination response headers are copied to the client
        // This sets if all proxy response headers are copied to the client response.
        // This setting is enabled by default and can be disabled by configuring the transform with a false value.
        // Transforms that reference specific headers will still be run if this is disabled.
        transformBuilderContext.CopyResponseHeaders = false;
        // This sets if all proxy response trailers are copied to the client response.
        // This setting is enabled by default and can be disabled by configuring the transform with a false value.
        // Transforms that reference specific headers will still be run if this is disabled.
        transformBuilderContext.CopyResponseTrailers = false;
        return transformBuilderContext;
    }
}
