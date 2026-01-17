# Student API

A RESTful API for managing student information with advanced gateway integration features.

## Features

### 1. Stable and Canary Version Support
- **Dual Deployment**: Supports both stable and canary versions running simultaneously
- **Version Configuration**: Uses separate configuration files:
  - `appsettings.stable.json` - Stable version configuration
  - `appsettings.canary.json` - Canary version configuration
- **Version Identification**: Each version identifies itself in responses with "stable version" or "canary version"

### 2. Gateway Protection with InternalGatewayToken
- **Gateway-Only Access**: All API endpoints require requests to come through the API Gateway
- **Token Validation**: Validates `X-Internal-Gateway-Token` header (value: `9801919d-b188-42ab-bb2d-7243aba370aa`)
- **Health Check Exclusion**: `/api/students/healthcheck` endpoint is exempt from gateway token validation
  - Can be accessed directly via Postman / Bruno or through gateway
  - Used for health monitoring and load balancing

### 3. API Version Header Support
- **x-api-version Header**: Supports version-based routing through gateway
- **Version Response**: API includes version information in all responses
- **Gateway Integration**: When header `x-api-version: v2` is provided, gateway routes to appropriate version

### 4. Port and Version Information in Responses
- **Response Metadata**: Every API response includes:
  - `Port`: The port number of the service instance that handled the request
  - `Version`: Service version (stable/canary) from configuration
- **Routing Traceability**: Helps identify which service instance (port) and version responded
- **Debugging Aid**: Useful for verifying gateway routing decisions

### 5. Enhanced Error Handling
- **Structured Error Responses**: Consistent error format across all endpoints
- **Environment-Aware Details**: Development environment returns stack traces; production provides generic messages
- **HTTP Status Codes**: Appropriate status codes for different error types:
  - 400: Bad Request (validation errors)
  - 401: Unauthorized
  - 403: Forbidden (gateway token missing/invalid)
  - 404: Not Found
  - 409: Conflict (business rule violations)
  - 500: Internal Server Error

### 6. API Endpoints

#### Health Check
```
GET /api/students/healthcheck
```
- No gateway token required
- Returns service health status
- Useful for load balancer health checks

#### Student Management
```
GET    /api/students                    - Get all students
GET    /api/students/{id}               - Get student by ID
POST   /api/students                    - Create new student
PUT    /api/students/{id}               - Update student
DELETE /api/students/{id}               - Delete student
GET    /api/students/by-major/{major}   - Get students by major
GET    /api/students/top/{minGPA}       - Get top students by GPA
POST   /api/students/{id}/courses       - Add course to student
```

### 7. Gateway Integration Features

#### Request Flow:
1. Client → API Gateway (with authentication)
2. Gateway adds `X-Internal-Gateway-Token` header
3. Gateway routes based on:
   - `X-Canary: true` header for canary routing
   - `x-api-version` header for version-based routing
   - Load balancing policies
4. Student API validates gateway token
5. Student API processes request and returns response with port/version info

#### Response Flow:
1. Student API → Gateway (with port/version in response)
2. Gateway → Client
3. Client can see which service instance processed the request

### 8. Configuration

#### Application Settings:
- `ApiSettings`: Student age limits, default page size
- `InternalGatewayToken`: Security token for gateway communication
- `version-control`: Identifies service version (stable/canary)

#### Port Configuration:
- Stable version: Port 7003 (default)
- Canary version: Port 7004 (default)
- Configurable via launch profiles

### 9. Running the Service

#### Start Stable Version:
```bash
dotnet run --launch-profile http-7003-stable-version
```

#### Start Canary Version:
```bash
dotnet run --launch-profile http-7004-canary-version
```

### 10. Testing

#### Direct Access (Health Check Only):
```bash
curl -X GET http://localhost:7003/api/students/healthcheck
```

#### Through Gateway:
```bash
# With JWT authentication and gateway token
curl -X GET http://localhost:7000/gateway/api/students \
  -H "Authorization: Bearer {jwt-token}" \
  -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa"
```

#### Version-Specific Request:
```bash
# Request v2 API version
curl -X GET http://localhost:7000/gateway/api/students \
  -H "Authorization: Bearer {jwt-token}" \
  -H "x-api-version: v2"
```

### 11. Sample Response
```json
{
  "success": true,
  "message": "Student data retrieved successfully",
  "data": [...],
  "version": "stable version",
  "port": 7003,
  "count": 5
}
```

### 12. Monitoring and Debugging

#### Response Headers to Check:
- `X-Response-Port`: Port of responding service
- `X-Api-Version`: Service version (stable/canary)
- Response body contains version and port in JSON structure

#### Gateway Routing Verification:
1. Check response `port` field to see which instance handled request
2. Check `version` field to see stable/canary version
3. Compare with gateway routing rules to verify correct routing

---

**Note**: This service is designed to work with the API Gateway and should not be accessed directly (except for health checks). All production traffic should flow through the gateway for security, load balancing, and version management.
