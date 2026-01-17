using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    private int GetCurrentPort() => HttpContext.Request.Host.Port ?? 0;

    // GET: api/students
    [HttpGet("healthcheck")]
    public ActionResult<ApiResponse<object>> HealthCheck()
    {
        var healthInfo = new
        {
            Status = "Healthy",
            Service = "Student API",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0",
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"
        };

        return ApiResponse<object>.SuccessResponse("Service is healthy and running", healthInfo, port: GetCurrentPort());
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<Student>>>> GetAllStudents()
    {
        // load too many records
        await Task.Delay(TimeSpan.FromSeconds(5));
        var students = await studentService.GetAllStudentsAsync();
        return ApiResponse<IEnumerable<Student>>.SuccessResponse("Student data retrieved successfully", students, students.Count(), port: GetCurrentPort());
    }

    // GET: api/students/{id}
    [HttpGet("{studentId}")]
    public async Task<ActionResult<ApiResponse<Student>>> GetStudent(int studentId)
    {
        var student = await studentService.GetStudentByIdAsync(studentId);

        if (student == null)
        {
            return NotFound(ApiResponse<Student>.ErrorResponse($"Student with ID {studentId} not found", port: GetCurrentPort()));
        }

        return ApiResponse<Student>.SuccessResponse("Student data retrieved successfully", student, port: GetCurrentPort());
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Student>>> CreateStudent([FromBody] CreateStudentDto studentDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Student>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        var student = await studentService.CreateStudentAsync(studentDto);
        return CreatedAtAction(
            nameof(GetStudent),
            new { studentId = student.Id },
            ApiResponse<Student>.SuccessResponse("Student data created successfully", student, port: GetCurrentPort()));
    }

    // PUT: api/students/{id}
    [HttpPut("{studentId}")]
    public async Task<ActionResult<ApiResponse<Student>>> UpdateStudent(int studentId, [FromBody] UpdateStudentDto studentDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Student>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        var updatedStudent = await studentService.UpdateStudentAsync(studentId, studentDto);

        if (updatedStudent == null)
        {
            return NotFound(ApiResponse<Student>.ErrorResponse($"Student with ID {studentId} not found", port: GetCurrentPort()));
        }

        return ApiResponse<Student>.SuccessResponse("Student data updated successfully", updatedStudent, port: GetCurrentPort());
    }

    // DELETE: api/students/{id}
    [HttpDelete("{studentId}")]
    public async Task<ActionResult<ApiResponse>> DeleteStudent(int studentId)
    {
        var result = await studentService.DeleteStudentAsync(studentId);

        if (!result)
        {
            return NotFound(ApiResponse.ErrorResponse($"Student with ID {studentId} not found", port: GetCurrentPort()));
        }

        return ApiResponse.SuccessResponse("Student data deleted successfully", port: GetCurrentPort());
    }

    // GET: api/students/by-major/{major}
    [HttpGet("by-major/{major}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Student>>>> GetStudentsByMajor(string major)
    {
        var students = await studentService.GetStudentsByMajorAsync(major);
        return ApiResponse<IEnumerable<Student>>.SuccessResponse($"Successfully retrieved student data for {major} major", students, students.Count(), port: GetCurrentPort());
    }

    // GET: api/students/top/{minGPA}
    [HttpGet("top/{minGPA}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<Student>>>> GetTopStudents(decimal minGPA)
    {
        if (minGPA < 0 || minGPA > 4.0M)
        {
            return BadRequest(ApiResponse<IEnumerable<Student>>.ErrorResponse("GPA must be between 0.0 and 4.0", port: GetCurrentPort()));
        }

        var students = await studentService.GetTopStudentsAsync(minGPA);
        return ApiResponse<IEnumerable<Student>>.SuccessResponse($"Successfully retrieved student data with GPA >= {minGPA}", students, students.Count(), port: GetCurrentPort());
    }

    // POST: api/students/{id}/courses
    [HttpPost("{studentId}/courses")]
    public async Task<ActionResult<ApiResponse<Student>>> AddCourse(int studentId, [FromBody] AddCourseDto addCourseDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest(ApiResponse<Student>.ErrorResponse("Input data validation failed", errors, port: GetCurrentPort()));
        }

        try
        {
            var student = await studentService.AddCourseAsync(studentId, addCourseDto);

            if (student == null)
            {
                return NotFound(ApiResponse<Student>.ErrorResponse($"Student with ID {studentId} not found", port: GetCurrentPort()));
            }

            return ApiResponse<Student>.SuccessResponse($"Successfully added course '{addCourseDto.CourseName}' for student {student.Name}", student, port: GetCurrentPort());
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse<Student>.ErrorResponse(ex.Message, port: GetCurrentPort()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<Student>.ErrorResponse(ex.Message, port: GetCurrentPort()));
        }
    }

    [HttpGet("debug/headers")]
    public IResult DebugHeaders()
    {
        return Results.Json(Request.Headers.ToDictionary(k => k.Key, v => v.Value.ToString()));
    }
}
