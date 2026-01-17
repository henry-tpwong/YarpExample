using CourseApi.Models;
using CourseApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    private int GetCurrentPort() => HttpContext.Request.Host.Port ?? 0;

    // GET: api/courses/healthcheck
    [HttpGet("healthcheck")]
    public ActionResult<ApiResponse<object>> HealthCheck()
    {
        var healthInfo = new
        {
            Status = "Healthy",
            Service = "Course API",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0",
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"
        };

        return ApiResponse<object>.SuccessResponse("Service is healthy and running", healthInfo, port: GetCurrentPort());
    }

    // GET: api/courses
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> GetAllCourses()
    {
        // load too many records
        await Task.Delay(TimeSpan.FromSeconds(5));
        var courses = await courseService.GetAllCoursesAsync();
        return ApiResponse<IEnumerable<Course>>.SuccessResponse("Course data retrieved successfully", courses, courses.Count(), port: GetCurrentPort());
    }

    // GET: api/courses/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<Course>>> GetCourse(int id)
    {
        var course = await courseService.GetCourseByIdAsync(id);

        if (course == null)
        {
            return NotFound(ApiResponse<Course>.ErrorResponse($"Course with ID {id} not found", port: GetCurrentPort()));
        }

        return ApiResponse<Course>.SuccessResponse("Course data retrieved successfully", course, port: GetCurrentPort());
    }

    // GET: api/courses/code/{code}
    [HttpGet("code/{code}")]
    public async Task<ActionResult<ApiResponse<Course>>> GetCourseByCode(string code)
    {
        var course = await courseService.GetCourseByCodeAsync(code);

        if (course == null)
        {
            return NotFound(ApiResponse<Course>.ErrorResponse($"Course with code {code} not found", port: GetCurrentPort()));
        }

        return ApiResponse<Course>.SuccessResponse("Course data retrieved successfully", course, port: GetCurrentPort());
    }

    // POST: api/courses
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Course>>> CreateCourse([FromBody] CreateCourseDto courseDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Course>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        try
        {
            var course = await courseService.CreateCourseAsync(courseDto);
            return CreatedAtAction(
                nameof(GetCourse),
                new { id = course.Id },
            ApiResponse<Course>.SuccessResponse("Course created successfully", course, port: GetCurrentPort()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<Course>.ErrorResponse(ex.Message, port: GetCurrentPort()));
        }
    }

    // PUT: api/courses/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<Course>>> UpdateCourse(int id, [FromBody] UpdateCourseDto courseDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Course>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        var updatedCourse = await courseService.UpdateCourseAsync(id, courseDto);

        if (updatedCourse == null)
        {
            return NotFound(ApiResponse<Course>.ErrorResponse($"Course with ID {id} not found", port: GetCurrentPort()));
        }

        return ApiResponse<Course>.SuccessResponse("Course data updated successfully", updatedCourse, port: GetCurrentPort());
    }

    // DELETE: api/courses/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteCourse(int id)
    {
        var result = await courseService.DeleteCourseAsync(id);

        if (!result)
        {
            return NotFound(ApiResponse.ErrorResponse($"Course with ID {id} not found", port: GetCurrentPort()));
        }

        return ApiResponse.SuccessResponse("Course data deleted successfully", port: GetCurrentPort());
    }

    // GET: api/courses/department/{department}
    [HttpGet("department/{department}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> GetCoursesByDepartment(string department)
    {
        var courses = await courseService.GetCoursesByDepartmentAsync(department);
        return ApiResponse<IEnumerable<Course>>.SuccessResponse($"Successfully retrieved course data for {department} department", courses, courses.Count(), port: GetCurrentPort());
    }

    // GET: api/courses/instructor/{instructor}
    [HttpGet("instructor/{instructor}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> GetCoursesByInstructor(string instructor)
    {
        var courses = await courseService.GetCoursesByInstructorAsync(instructor);
        return ApiResponse<IEnumerable<Course>>.SuccessResponse($"Successfully retrieved course data for instructor {instructor}", courses, courses.Count(), port: GetCurrentPort());
    }

    // GET: api/courses/active
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> GetActiveCourses()
    {
        var courses = await courseService.GetActiveCoursesAsync();
        return ApiResponse<IEnumerable<Course>>.SuccessResponse("Successfully retrieved active courses", courses, courses.Count(), port: GetCurrentPort());
    }

    // GET: api/courses/available
    [HttpGet("available")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> GetCoursesWithAvailableSeats()
    {
        var courses = await courseService.GetCoursesWithAvailableSeatsAsync();
        return ApiResponse<IEnumerable<Course>>.SuccessResponse("Successfully retrieved courses with available seats", courses, courses.Count(), port: GetCurrentPort());
    }

    // GET: api/courses/search/{keyword}
    [HttpGet("search/{keyword}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> SearchCourses(string keyword)
    {
        var courses = await courseService.SearchCoursesAsync(keyword);
        return ApiResponse<IEnumerable<Course>>.SuccessResponse($"Search results for '{keyword}'", courses, courses.Count(), port: GetCurrentPort());
    }

    // POST: api/courses/{id}/enroll
    [HttpPost("{id}/enroll")]
    public async Task<ActionResult<ApiResponse<Course>>> EnrollStudent(int id, [FromBody] EnrollStudentDto enrollDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Course>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        try
        {
            var course = await courseService.EnrollStudentAsync(id, enrollDto);

            if (course == null)
            {
                return NotFound(ApiResponse<Course>.ErrorResponse($"Course with ID {id} not found", port: GetCurrentPort()));
            }

            return ApiResponse<Course>.SuccessResponse("Student enrolled successfully", course, port: GetCurrentPort());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<Course>.ErrorResponse(ex.Message, port: GetCurrentPort()));
        }
    }

    // POST: api/courses/{id}/drop
    [HttpPost("{id}/drop")]
    public async Task<ActionResult<ApiResponse<Course>>> DropStudent(int id, [FromBody] DropCourseDto dropDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Course>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        var course = await courseService.DropStudentAsync(id, dropDto);

        if (course == null)
        {
                return NotFound(ApiResponse<Course>.ErrorResponse($"Course with ID {id} not found", port: GetCurrentPort()));
        }

        return ApiResponse<Course>.SuccessResponse("Student dropped course successfully", course, port: GetCurrentPort());
    }

    // GET: api/courses/stats/total
    [HttpGet("stats/total")]
    public async Task<ActionResult<ApiResponse<object>>> GetTotalCourses()
    {
        var total = await courseService.GetTotalCoursesAsync();
        var active = await courseService.GetTotalActiveCoursesAsync();
        return ApiResponse<object>.SuccessResponse("Course statistics", new
        {
            TotalCourses = total,
            TotalActiveCourses = active,
            InactiveCourses = total - active
        }, port: GetCurrentPort());
    }

    // GET: api/courses/stats/department
    [HttpGet("stats/department")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, int>>>> GetCoursesByDepartmentCount()
    {
        var counts = await courseService.GetCoursesByDepartmentCountAsync();
        return ApiResponse<Dictionary<string, int>>.SuccessResponse("Course count by department", counts, port: GetCurrentPort());
    }

    // GET: api/courses/{id}/can-enroll
    [HttpGet("{id}/can-enroll")]
    public async Task<ActionResult<ApiResponse<object>>> CanEnroll(int id)
    {
        var canEnroll = await courseService.CanEnrollAsync(id);
        return ApiResponse<object>.SuccessResponse("Course enrollment status", new
        {
            CourseId = id,
            CanEnroll = canEnroll
        }, port: GetCurrentPort());
    }
}
