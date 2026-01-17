using CourseApi.Models;
using CourseApi.Repositories;

namespace CourseApi.Services;

public interface ICourseService
{
    Task<IEnumerable<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int id);
    Task<Course?> GetCourseByCodeAsync(string code);
    Task<Course> CreateCourseAsync(CreateCourseDto courseDto);
    Task<Course?> UpdateCourseAsync(int id, UpdateCourseDto courseDto);
    Task<bool> DeleteCourseAsync(int id);

    // Query functions 
    // 查詢功能
    Task<IEnumerable<Course>> GetCoursesByDepartmentAsync(string department);
    Task<IEnumerable<Course>> GetCoursesByInstructorAsync(string instructor);
    Task<IEnumerable<Course>> GetActiveCoursesAsync();
    Task<IEnumerable<Course>> GetCoursesWithAvailableSeatsAsync();
    Task<IEnumerable<Course>> SearchCoursesAsync(string keyword);

    // Enrollment/Drop functions 
    // 選課/退選功能
    Task<Course?> EnrollStudentAsync(int courseId, EnrollStudentDto enrollDto);
    Task<Course?> DropStudentAsync(int courseId, DropCourseDto dropDto);

    // Statistical functions 
    // 統計功能
    Task<int> GetTotalCoursesAsync();
    Task<int> GetTotalActiveCoursesAsync();
    Task<Dictionary<string, int>> GetCoursesByDepartmentCountAsync();

    // Validation functions 
    // 驗證功能
    Task<bool> CanEnrollAsync(int courseId);
}

public class CourseService(ICourseRepository courseRepository) : ICourseService
{
    public Task<IEnumerable<Course>> GetAllCoursesAsync()
    {
        return courseRepository.GetAllAsync();
    }

    public Task<Course?> GetCourseByIdAsync(int id)
    {
        return courseRepository.GetByIdAsync(id);
    }

    public Task<Course?> GetCourseByCodeAsync(string code)
    {
        return courseRepository.GetByCodeAsync(code);
    }

    public async Task<Course> CreateCourseAsync(CreateCourseDto courseDto)
    {
        var course = new Course
        {
            Code = courseDto.Code,
            Name = courseDto.Name,
            Description = courseDto.Description,
            Credits = courseDto.Credits,
            Instructor = courseDto.Instructor,
            Department = courseDto.Department,
            StartDate = courseDto.StartDate,
            EndDate = courseDto.EndDate,
            MaxStudents = courseDto.MaxStudents,
            Price = courseDto.Price,
            Prerequisites = courseDto.Prerequisites ?? new List<string>(),
            Tags = courseDto.Tags ?? new List<string>()
        };

        return await courseRepository.CreateAsync(course);
    }

    public async Task<Course?> UpdateCourseAsync(int id, UpdateCourseDto courseDto)
    {
        return await courseRepository.UpdateAsync(id, course =>
        {
            if (!string.IsNullOrEmpty(courseDto.Name))
                course.Name = courseDto.Name;

            if (!string.IsNullOrEmpty(courseDto.Description))
                course.Description = courseDto.Description;

            if (courseDto.Credits.HasValue)
                course.Credits = courseDto.Credits.Value;

            if (!string.IsNullOrEmpty(courseDto.Instructor))
                course.Instructor = courseDto.Instructor;

            if (courseDto.EndDate.HasValue)
                course.EndDate = courseDto.EndDate.Value;

            if (courseDto.MaxStudents.HasValue)
                course.MaxStudents = courseDto.MaxStudents.Value;

            if (courseDto.IsActive.HasValue)
                course.IsActive = courseDto.IsActive.Value;

            if (courseDto.Price.HasValue)
                course.Price = courseDto.Price.Value;

            if (courseDto.Tags != null)
                course.Tags = courseDto.Tags;
        });
    }

    public Task<bool> DeleteCourseAsync(int id)
    {
        return courseRepository.DeleteAsync(id);
    }

    public Task<IEnumerable<Course>> GetCoursesByDepartmentAsync(string department)
    {
        return courseRepository.GetByDepartmentAsync(department);
    }

    public Task<IEnumerable<Course>> GetCoursesByInstructorAsync(string instructor)
    {
        return courseRepository.GetByInstructorAsync(instructor);
    }

    public Task<IEnumerable<Course>> GetActiveCoursesAsync()
    {
        return courseRepository.GetActiveCoursesAsync();
    }

    public Task<IEnumerable<Course>> GetCoursesWithAvailableSeatsAsync()
    {
        return courseRepository.GetCoursesWithAvailableSeatsAsync();
    }

    public Task<IEnumerable<Course>> SearchCoursesAsync(string keyword)
    {
        return courseRepository.SearchCoursesAsync(keyword);
    }

    public async Task<Course?> EnrollStudentAsync(int courseId, EnrollStudentDto enrollDto)
    {
        return await courseRepository.EnrollStudentAsync(courseId);
    }

    public async Task<Course?> DropStudentAsync(int courseId, DropCourseDto dropDto)
    {
        return await courseRepository.DropStudentAsync(courseId);
    }

    public Task<int> GetTotalCoursesAsync()
    {
        return courseRepository.GetTotalCoursesAsync();
    }

    public Task<int> GetTotalActiveCoursesAsync()
    {
        return courseRepository.GetTotalActiveCoursesAsync();
    }

    public Task<Dictionary<string, int>> GetCoursesByDepartmentCountAsync()
    {
        return courseRepository.GetCoursesByDepartmentCountAsync();
    }

    public Task<bool> CanEnrollAsync(int courseId)
    {
        return courseRepository.CanEnrollAsync(courseId);
    }
}
