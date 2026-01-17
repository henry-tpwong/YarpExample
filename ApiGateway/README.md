# API Gateway - YARP-based Microservices Gateway

## Overview

This API Gateway is built using **YARP (Yet Another Reverse Proxy)** for .NET 8.0, serving as a robust microservices gateway that provides advanced routing, security, monitoring, and traffic management capabilities. The gateway supports both English and Chinese documentation throughout the codebase.

## Quick Start

### 1. **Start All Services**
Use the provided batch script to start all services with one click:
```bash
# Windows
services-start-all.bat

# Or manually start each service:
# Gateway (port 7000): cd ApiGateway && dotnet run --launch-profile http
# Course API (port 7001): cd CourseApi && dotnet run --launch-profile http-port-7001
# Course API (port 7002): cd CourseApi && dotnet run --launch-profile http-port-7002
# Student API Stable (port 7003): cd StudentApi && dotnet run --launch-profile http-7003-stable-version
# Student API Canary (port 7004): cd StudentApi && dotnet run --launch-profile http-7004-canary-version
```

### 2. **Test the Gateway**
Once all services are running, test the gateway endpoints:
```bash
# Test Student API through gateway (80% to stable, 20% to canary)
curl http://localhost:7000/gateway/api/students

# Test Course API through gateway (Round Robin)
curl http://localhost:7000/gateway/api/courses

# Test with canary header (routes to canary version)
curl -H "X-Canary: true" http://localhost:7000/gateway/api/students
```

## Key Features

### 1. **Reverse Proxy with YARP**
- Dynamic routing configuration from `appsettings.json`
- Path-based routing with wildcard support (`/{**catch-all}`)
- Request/response transformation pipeline
- Custom HTTP client factory for fine-grained control

### 2. **JWT Authentication & Authorization**
- JWT Bearer token validation
- Configurable issuer, audience, and signing key
- Support for HMAC-SHA256 (HS256) symmetric encryption
- Customizable validation options (issuer, audience, lifetime, signing key)
- Configurable clock skew tolerance

### 3. **Distributed Tracing with OpenTelemetry**
- Integration with OpenTelemetry for distributed tracing
- ASP.NET Core and HTTP client instrumentation
- OTLP (OpenTelemetry Protocol) exporter support
- Service name identification (`yarpProxy`)

### 4. **Output Caching**
- Response caching with customizable policies
- Cache variance based on query strings, headers (Authorization, x-api-version, X-Canary)
- 30-second expiration time for student API cache
- Cache tagging for targeted invalidation

### 5. **Rate Limiting**
- Fixed window rate limiting (4 requests per 12 seconds)
- Configurable queue capacity (2 requests)
- FIFO (First-In-First-Out) queue processing
- HTTP 503 responses for exceeded limits
- IP-based client differentiation

### 6. **Load Balancing Strategies**
- **Weighted Load Balancing for Student API (80%/20% Traffic Split)**:
  - **student-stable-route**: Routes 80% of traffic to stable version (`localhost:7003`) - default route (Priority 2)
  - **student-canary-route**: Routes 20% of traffic to canary version (`localhost:7004`) - requires `X-Canary: true` header (Priority 1)
  - **Testing Methodology**: The two routes with different priorities test 80% vs 20% traffic distribution for canary deployments
  - **Header-based routing**: Use `X-Canary: true` header to explicitly route to canary version
- **RoundRobin Load Balancing for Course API**:
  - **courseRoute**: Simple Round Robin load balancing between two destinations (`localhost:7001`, `localhost:7002`)
  - No weighting - equal distribution between stable and canary destinations
- Configurable session affinity (sticky sessions)
- Health check integration with ConsecutiveFailures policy

### 7. **Canary Deployment Support**
- Custom `CanaryMiddleware` for deployment routing
- Header-based canary detection (`X-Canary`)
- Priority-based routing (canary routes checked first)
- Graceful fallback to stable versions

### 8. **Health Monitoring**
- Active health checks for all clusters
- Configurable intervals (10 seconds) and timeouts
- Consecutive failures threshold (3 failures)
- Automatic destination marking as unhealthy/healthy

### 9. **Request/Response Transformation**
- Path prefix removal (`/gateway`)
- **`X-Internal-Gateway-Token`**: Security token injected into all requests to prevent direct calls to backend services. Backend services verify this token to ensure requests come through the gateway.
- X-Forwarded headers for proxy chain tracking
- Request header copying control
- Custom transform providers for extensibility

### 10. **Security Features**
- TLS protocol configuration (TLS 1.1, 1.2, 1.3)
- Configurable maximum connections per server (10)
- Development-only certificate validation bypass
- Request activity timeout (90 seconds)
- CORS policy configuration

### 11. **Session Affinity (Sticky Sessions)**
- HashCookie strategy for session persistence
- Secure, HttpOnly cookies for HTTPS environments
- Configurable affinity key names
- Failure policy for redistribution

## Architecture

### Project Structure
```
ApiGateway/
├── Extensions/           # Service collection extensions
├── Filters/             # Custom filters and middleware
├── HttpClientFactory/   # Custom HTTP client factory
├── LoadBalance/         # Load balancing middleware
├── Models/Configs/      # Configuration models
└── Program.cs           # Main application entry point
```

### Configuration Files
- `appsettings.json` - Main configuration with detailed bilingual comments
- `Program.cs` - Application setup with comprehensive configuration

## Configuration Details

### JWT Configuration
```json
"Jwt": {
  "Issuer": "https://auth.mycorp.local",
  "Audience": "api://mycorp-gateway",
  "SigningKey": "5aE9jL7qX2uV8wR3yT0pN6sC4dB1kF9zG8hD2mQ",
  "ValidateIssuer": true,
  "ValidateAudience": true,
  "ValidateLifetime": true,
  "ValidateIssuerSigningKey": true,
  "ClockSkewSeconds": 300
}
```

### Reverse Proxy Routes
1. **student-canary-route** (Priority: 1)
   - Path: `/gateway/api/students/{**catch-all}`
   - Requires `X-Canary: true` header
   - Routes to: `student-canary-cluster` (localhost:7004)

2. **student-stable-route** (Priority: 2)
   - Path: `/gateway/api/students/{**catch-all}`
   - Default route (no header requirement)
   - Routes to: `student-stable-cluster` (localhost:7003)

3. **courseRoute**
   - Path: `/gateway/api/courses/{**catch-all}`
   - Routes to: `course-cluster` (localhost:7001, localhost:7002)
   - RoundRobin load balancing

### Cluster Configuration
- **student-stable-cluster**: Single destination (localhost:7003)
- **student-canary-cluster**: Single destination (localhost:7004)
- **course-cluster**: Multiple destinations with RoundRobin
  - Stable: localhost:7001
  - Canary: localhost:7002

## Usage Examples

### Starting the Gateway
```bash
dotnet run --launch-profile https
```

### API Endpoints
```
# Student API (through gateway)
GET http://localhost:7000/gateway/api/students
GET http://localhost:7000/gateway/api/students/123

# Course API (through gateway)
GET http://localhost:7000/gateway/api/courses
POST http://localhost:7000/gateway/api/courses

# With canary header
GET http://localhost:7000/gateway/api/students
X-Canary: true
```

### Health Checks
```
# Student API health check
GET http://localhost:7003/api/students/healthcheck

# Course API health check
GET http://localhost:7001/api/courses/healthcheck
```

## Development Features

### Bilingual Documentation
- All code comments provided in both English and Chinese
- Configuration files include detailed explanatory comments
- Teaching-oriented documentation explaining "why" not just "what"

### Debug Headers
Access debug endpoint to inspect headers:
```
GET http://localhost:7000/gateway/api/students/debug/headers
```

### Custom Transforms
Example custom headers added by transforms:
- `x-custom-transform-request-header`
- `x-custom-transform-response-header`
- `x-current-timestamp` (from CustomTransformProvider)

## Performance Considerations

### Connection Management
- Maximum 10 connections per destination server
- HTTP/2 multiple connections enabled
- 90-second connect timeout
- No automatic redirects or decompression

### Caching Strategy
- Student API responses cached for 30 seconds
- Cache varies by Authorization header and API version
- Separate caching for canary vs stable versions

### Rate Limiting
- Protects gateway from excessive traffic
- Prevents backend service overload
- Configurable windows and queue limits

## Security Notes

### Production Considerations
1. **JWT Signing Key**: Store in UserSecrets/Environment Variables/KeyVault
2. **Certificate Validation**: Disable `DangerousAcceptAnyServerCertificate` in production
3. **TLS Protocols**: Prefer TLS 1.2/1.3 over deprecated TLS 1.1
4. **Headers**: Ensure proper X-Forwarded headers for security audits

### Development Settings
- Self-signed certificates accepted
- Debug-level logging enabled
- Detailed error messages in development environment

## Monitoring and Observability

### OpenTelemetry Integration
- Traces requests through the gateway
- Instruments both incoming and outgoing HTTP calls
- Exports to OTLP-compatible collectors

### Health Monitoring
- Active health checks every 10 seconds
- 3 consecutive failures mark destination as unhealthy
- Automatic recovery on first successful response

### Logging
- YARP-specific debug logging
- Microsoft and hosting lifetime debug information
- Gateway operation details

## Extensibility

### Custom Filters
- `VersionBasedRoutingFilter`: Validates route configurations
- `CustomTransformProvider`: Adds custom request transformations
- `CanaryMiddleware`: Implements canary deployment logic

### Extension Points
1. **ServiceCollectionExtensions**: Add custom authentication schemes
2. **TransformBuilderExtensions**: Create custom request/response transforms
3. **Custom HTTP Client Factory**: Modify HTTP client behavior

## Deployment Scenarios

### Canary Deployment
1. Deploy new version to canary cluster
2. Route 20% traffic using `X-Canary: true` header
3. Monitor metrics and error rates
4. Gradually increase traffic or rollback

### Blue-Green Deployment
1. Use different port clusters (7001/7002, 7003/7004)
2. Switch traffic at router level
3. Instant rollback capability

### Session Affinity
- Enable for stateful applications
- Use HashCookie strategy for performance
- Configure failure redistribution policies

## Troubleshooting

### Common Issues
1. **PathRemovePrefix errors**: Ensure paths start with `/`
2. **JWT validation failures**: Check issuer, audience, and signing key
3. **Rate limiting 503s**: Adjust `PermitLimit` and `QueueLimit`
4. **Health check failures**: Verify backend service availability

### Debugging Tools
- Use debug headers endpoint
- Check OpenTelemetry traces
- Monitor gateway logs
- Validate configuration with `VersionBasedRoutingFilter`

## Dependencies

### NuGet Packages
- `Yarp.ReverseProxy` (2.3.0) - Core reverse proxy functionality
- `Microsoft.AspNetCore.Authentication.JwtBearer` (8.0.22) - JWT authentication
- `OpenTelemetry` suite (1.14.0) - Distributed tracing
- `Swashbuckle.AspNetCore` (6.4.0) - API documentation (if enabled)

## Future Enhancements

### Planned Features
1. **API Documentation**: Swagger/OpenAPI integration
2. **Metrics Export**: Prometheus metrics endpoint
3. **Configuration UI**: Web-based configuration management
4. **Plugin System**: Dynamic filter/transform loading
5. **Multi-tenancy**: Tenant-aware routing and policies

### Scalability Improvements
1. **Cluster Management**: Dynamic cluster configuration
2. **Circuit Breakers**: Advanced failure handling
3. **Request Buffering**: Large payload support
4. **WebSocket Support**: Real-time communication

## Conclusion

This API Gateway provides a comprehensive solution for microservices architecture, combining the power of YARP with enterprise-grade features for security, monitoring, and traffic management. The bilingual documentation ensures accessibility for both English and Chinese-speaking development teams, while the modular architecture allows for easy extension and customization.

---

**Note**: This README is based on the configuration in `Program.cs` and `appsettings.json`. For the most up-to-date information, refer to the source code files which contain detailed bilingual comments explaining each configuration option and implementation detail.
