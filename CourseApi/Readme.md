# Course API

A RESTful API for managing course information with advanced gateway integration and versioning support.

## Features

### 1. Gateway Protection with InternalGatewayToken
- **Gateway-Only Access**: All API endpoints require requests to come through the API Gateway
- **Token Validation**: Validates `X-Internal-Gateway-Token` header (value: `9801919d-b188-42ab-bb2d-7243aba370aa`)
- **Health Check Exclusion**: `/api/courses/healthcheck` endpoint is exempt from gateway token validation
  - Can be accessed directly via Postman / Bruno or through gateway
  - Used for load balancer health monitoring and service discovery

### 2. Dynamic API Version Support
- **x-api-version Header**: Supports dynamic version-based responses
- **Version Detection**: Automatically detects version from request headers:
  - `x-api-version: v2` → Returns "v2 (new version)" in responses
  - Any other value or no header → Returns "(old version)" in responses
- **Real-time Version Switching**: Same endpoint returns different version identifiers based on request headers

### 3. Port and Version Information in Responses
- **Response Metadata**: Every API response includes:
  - `Port`: The port number of the service instance that handled the request
  - `Version`: Dynamic version identifier based on request headers
- **Routing Traceability**: Helps identify which service instance processed the request
- **Gateway Integration**: Gateway can use version headers to implement A/B testing or phased rollouts

### 4. Multi-Instance Load Balancing
- **RoundRobin Load Balancing**: Configured for high availability and scalability
- **Dual Instance Support**: Runs on ports 7001 and 7002 by default
- **Health Check Integration**: Each instance provides health status for load balancer monitoring
- **Active Health Checking**: Gateway periodically checks instance health (every 10 seconds)

### 5. Enhanced Error Handling
- **Structured Error Responses**: Consistent error format across all endpoints
- **Gateway-Compatible Errors**: Errors formatted for proper gateway handling
- **HTTP Status Codes**: Appropriate status codes for different scenarios

### 6. Comprehensive Course Management

#### Core Course Operations:
```
GET    /api/courses                    - Get all courses (with 5-second delay for load testing)
GET    /api/courses/{id}               - Get course by ID
GET    /api/courses/code/{code}        - Get course by code
POST   /api/courses                    - Create new course
PUT    /api/courses/{id}               - Update course
DELETE /api/courses/{id}               - Delete course
```

#### Advanced Course Features:
```
GET    /api/courses/department/{dept}  - Get courses by department
GET    /api/courses/instructor/{name}  - Get courses by instructor
GET    /api/courses/active             - Get active courses only
GET    /api/courses/available          - Get courses with available seats
GET    /api/courses/search/{keyword}   - Search courses by keyword
POST   /api/courses/{id}/enroll        - Enroll student in course
POST   /api/courses/{id}/drop          - Drop student from course
```

#### Course Analytics:
```
GET    /api/courses/stats/total        - Get total course statistics
GET    /api/courses/stats/department   - Get course counts by department
GET    /api/courses/{id}/can-enroll    - Check if course can accept enrollments
```

### 7. Gateway Integration Features

#### Request Flow:
1. Client → API Gateway (port 7000)
2. Gateway routes to Course API cluster
3. Gateway adds `X-Internal-Gateway-Token` header
4. Course API validates gateway token
5. Course API processes request and returns response with port/version info

#### Response Flow:
1. Course API → Gateway (with port in response)
2. Gateway → Client
3. Client can see which instance (port) processed the request

#### Gateway Configuration:
- **Route**: `/gateway/api/courses/{**catch-all}`
- **Cluster**: `course-cluster` with RoundRobin load balancing
- **Destinations**: 
  - `stable-destination`: http://localhost:7001
  - `canary-destination`: http://localhost:7002
- **Health Check**: Active health checking on `/api/courses/healthcheck`

### 8. Health Check System
```
GET /api/courses/healthcheck
```
- No gateway token required
- Returns comprehensive health information:
  - Service status
  - Service name
  - Timestamp
  - Version
  - Environment
- Used by gateway for:
  - Load balancer health monitoring
  - Automatic instance failure detection
  - Service discovery

### 9. Configuration

#### Application Settings:
- `CourseApi`: Default settings for pagination, price limits, currency
- `InternalGatewayToken`: Security token for gateway communication
- `Logging`: Configurable log levels for development/production

#### Port Configuration:
- Instance 1: Port 7001 (default)
- Instance 2: Port 7002 (default)
- Configurable via launch profiles

### 10. Running the Service

#### Start First Instance (Port 7001):
```bash
dotnet run --launch-profile http-port-7001
```

#### Start Second Instance (Port 7002):
```bash
dotnet run --launch-profile http-port-7002
```

### 11. Testing

#### Direct Access (Health Check Only):
```bash
curl -X GET http://localhost:7001/api/courses/healthcheck
```

#### Through Gateway:
```bash
# Basic request through gateway
curl -X GET http://localhost:7000/gateway/api/courses \
  -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa"

# With version header
curl -X GET http://localhost:7000/gateway/api/courses \
  -H "X-Internal-Gateway-Token: 9801919d-b188-42ab-bb2d-7243aba370aa" \
  -H "x-api-version: v2"
```

#### Version Testing:
```bash
# Old version (default)
curl -X GET http://localhost:7001/api/courses/1 \
  -H "X-Internal-Gateway-Token: {token}"

# New version (v2)
curl -X GET http://localhost:7001/api/courses/1 \
  -H "X-Internal-Gateway-Token: {token}" \
  -H "x-api-version: v2"
```

### 12. Sample Responses

#### Health Check Response:
```json
{
  "success": true,
  "message": "Service is healthy and running",
  "data": {
    "status": "Healthy",
    "service": "Course API",
    "timestamp": "2023-12-20T09:34:23Z",
    "version": "1.0.0",
    "environment": "Development"
  },
  "version": "(old version)",
  "port": 7001
}
```

#### Course Response (v2):
```json
{
  "success": true,
  "message": "Course data retrieved successfully",
  "data": {
    "id": 1,
    "code": "CS101",
    "name": "Programming Fundamentals",
    "description": "Learn basic programming concepts and C# language",
    "credits": 3,
    "instructor": "Professor Wang",
    "department": "Computer Science"
  },
  "version": "v2 (new version)",
  "port": 7002
}
```

### 13. Monitoring and Debugging

#### Key Response Fields:
- `port`: Identifies which instance (7001 or 7002) handled the request
- `version`: Shows detected API version (old/new based on header)
- Success/failure indicators for easy monitoring

#### Gateway Routing Verification:
1. Check response `port` field to see which instance processed request
2. Multiple requests should show different ports (RoundRobin load balancing)
3. Version header changes should be reflected in response `version` field

### 14. Business Rules and Validation

#### Course Enrollment:
- Maximum student capacity enforcement
- Duplicate enrollment prevention
- Prerequisite validation
- Active course status checking

#### Course Management:
- Unique course code enforcement
- Date validation (start date before end date)
- Price range validation (0-100,000)
- Credit range validation (1-10 credits)

### 15. Sample Data

The API comes pre-loaded with sample courses for testing:
- CS101: Programming Fundamentals (Computer Science)
- CS201: Data Structures and Algorithms (Computer Science)
- AI301: Machine Learning Fundamentals (Artificial Intelligence)
- SE401: Software Engineering (Software Engineering)
- DB301: Database Systems (Information Management)

---

**Note**: This service is designed for gateway integration. All production traffic should flow through the API Gateway for security, load balancing, and version management. Health checks are the only endpoints accessible directly for monitoring purposes.
