using CourseApi.Models;

namespace CourseApi.Repositories;

public interface ICourseRepository
{
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<Course?> GetByCodeAsync(string code);
    Task<Course> CreateAsync(Course course);
    Task<Course?> UpdateAsync(int id, Action<Course> updateAction);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Course>> GetByDepartmentAsync(string department);
    Task<IEnumerable<Course>> GetByInstructorAsync(string instructor);
    Task<IEnumerable<Course>> GetActiveCoursesAsync();
    Task<IEnumerable<Course>> GetCoursesWithAvailableSeatsAsync();
    Task<IEnumerable<Course>> SearchCoursesAsync(string keyword);
    Task<Course?> EnrollStudentAsync(int courseId);
    Task<Course?> DropStudentAsync(int courseId);
    Task<int> GetTotalCoursesAsync();
    Task<int> GetTotalActiveCoursesAsync();
    Task<Dictionary<string, int>> GetCoursesByDepartmentCountAsync();
    Task<bool> CanEnrollAsync(int courseId);
}

public class InMemoryCourseRepository : ICourseRepository
{
    private readonly Dictionary<int, Course> _courses = new();
    private readonly Dictionary<string, int> _courseCodeToId = new();
    private int _nextId = 1;

    public InMemoryCourseRepository()
    {
        InitializeSampleData();
    }

    private void InitializeSampleData()
    {
        var now = DateTime.Now;

        var sampleCourses = new List<Course>
        {
            new Course
            {
                Id = _nextId++,
                Code = "CS101",
                Name = "Programming Fundamentals",
                Description = "Learn basic programming concepts and C# language",
                Credits = 3,
                Instructor = "Professor Wang",
                Department = "Computer Science",
                StartDate = now.AddMonths(-2),
                EndDate = now.AddMonths(4),
                MaxStudents = 50,
                CurrentStudents = 45,
                Price = 15000,
                Prerequisites = new List<string>(),
                Tags = new List<string> { "Programming", "C#", "Fundamentals" }
            },
            new Course
            {
                Id = _nextId++,
                Code = "CS201",
                Name = "Data Structures and Algorithms",
                Description = "Learn basic data structures and algorithm analysis",
                Credits = 4,
                Instructor = "Professor Li",
                Department = "Computer Science",
                StartDate = now.AddMonths(-1),
                EndDate = now.AddMonths(5),
                MaxStudents = 40,
                CurrentStudents = 38,
                Price = 18000,
                Prerequisites = new List<string> { "CS101" },
                Tags = new List<string> { "Data Structures", "Algorithms", "Advanced" }
            },
            new Course
            {
                Id = _nextId++,
                Code = "AI301",
                Name = "Machine Learning Fundamentals",
                Description = "Introduction to basic concepts and applications of machine learning",
                Credits = 4,
                Instructor = "Professor Zhang",
                Department = "Artificial Intelligence",
                StartDate = now,
                EndDate = now.AddMonths(6),
                MaxStudents = 30,
                CurrentStudents = 25,
                Price = 20000,
                Prerequisites = new List<string> { "CS201", "MATH101" },
                Tags = new List<string> { "Machine Learning", "AI", "Data Science" }
            },
            new Course
            {
                Id = _nextId++,
                Code = "SE401",
                Name = "Software Engineering",
                Description = "Software development processes and project management",
                Credits = 3,
                Instructor = "Professor Chen",
                Department = "Software Engineering",
                StartDate = now.AddMonths(1),
                EndDate = now.AddMonths(7),
                MaxStudents = 35,
                CurrentStudents = 20,
                Price = 16000,
                Prerequisites = new List<string> { "CS201" },
                Tags = new List<string> { "Software Engineering", "Project Management", "Development Process" }
            },
            new Course
            {
                Id = _nextId++,
                Code = "DB301",
                Name = "Database Systems",
                Description = "Learn relational database design and management",
                Credits = 3,
                Instructor = "Professor Lin",
                Department = "Information Management",
                StartDate = now.AddMonths(-3),
                EndDate = now.AddMonths(3),
                MaxStudents = 45,
                CurrentStudents = 42,
                IsActive = false,
                Price = 14000,
                Prerequisites = new List<string> { "CS101" },
                Tags = new List<string> { "Database", "SQL", "Management" }
            }
        };

        foreach (var course in sampleCourses)
        {
            _courses[course.Id] = course;
            _courseCodeToId[course.Code.ToUpper()] = course.Id;
        }
    }

    public Task<IEnumerable<Course>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Course>>(_courses.Values.OrderBy(c => c.Code));
    }

    public Task<Course?> GetByIdAsync(int id)
    {
        _courses.TryGetValue(id, out var course);
        return Task.FromResult(course);
    }

    public Task<Course?> GetByCodeAsync(string code)
    {
        if (_courseCodeToId.TryGetValue(code.ToUpper(), out var id))
        {
            return GetByIdAsync(id);
        }
        return Task.FromResult<Course?>(null);
    }

    public Task<Course> CreateAsync(Course course)
    {
        // Check if course code already exists 
        // 檢查課程代碼是否已存在
        if (_courseCodeToId.ContainsKey(course.Code.ToUpper()))
        {
            throw new ArgumentException($"Course code '{course.Code}' already exists");
        }

        course.Id = _nextId++;
        _courses[course.Id] = course;
        _courseCodeToId[course.Code.ToUpper()] = course.Id;
        return Task.FromResult(course);
    }

    public Task<Course?> UpdateAsync(int id, Action<Course> updateAction)
    {
        if (!_courses.TryGetValue(id, out var course))
            return Task.FromResult<Course?>(null);

        updateAction(course);
        return Task.FromResult<Course?>(course);
    }

    public Task<bool> DeleteAsync(int id)
    {
        if (_courses.TryGetValue(id, out var course))
        {
            _courseCodeToId.Remove(course.Code.ToUpper());
            return Task.FromResult(_courses.Remove(id));
        }
        return Task.FromResult(false);
    }

    public Task<IEnumerable<Course>> GetByDepartmentAsync(string department)
    {
        var courses = _courses.Values
            .Where(c => c.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Code);
        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    public Task<IEnumerable<Course>> GetByInstructorAsync(string instructor)
    {
        var courses = _courses.Values
            .Where(c => c.Instructor.Equals(instructor, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Code);
        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    public Task<IEnumerable<Course>> GetActiveCoursesAsync()
    {
        var courses = _courses.Values
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code);
        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    public Task<IEnumerable<Course>> GetCoursesWithAvailableSeatsAsync()
    {
        var courses = _courses.Values
            .Where(c => c.IsActive && c.CurrentStudents < c.MaxStudents)
            .OrderBy(c => c.Code);
        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    public Task<IEnumerable<Course>> SearchCoursesAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return GetAllAsync();

        var lowerKeyword = keyword.ToLower();
        var courses = _courses.Values
            .Where(c =>
                c.Code.ToLower().Contains(lowerKeyword) ||
                c.Name.ToLower().Contains(lowerKeyword) ||
                c.Description.ToLower().Contains(lowerKeyword) ||
                c.Instructor.ToLower().Contains(lowerKeyword) ||
                c.Tags.Any(t => t.ToLower().Contains(lowerKeyword)))
            .OrderBy(c => c.Code);
        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    public Task<Course?> EnrollStudentAsync(int courseId)
    {
        if (!_courses.TryGetValue(courseId, out var course))
            return Task.FromResult<Course?>(null);

        if (!course.IsOpenForEnrollment)
            throw new InvalidOperationException("Course is not open for enrollment");

        if (course.CurrentStudents >= course.MaxStudents)
            throw new InvalidOperationException("Course is full");

        course.CurrentStudents++;
        return Task.FromResult<Course?>(course);
    }

    public Task<Course?> DropStudentAsync(int courseId)
    {
        if (!_courses.TryGetValue(courseId, out var course))
            return Task.FromResult<Course?>(null);

        if (course.CurrentStudents > 0)
            course.CurrentStudents--;

        return Task.FromResult<Course?>(course);
    }

    public Task<int> GetTotalCoursesAsync()
    {
        return Task.FromResult(_courses.Count);
    }

    public Task<int> GetTotalActiveCoursesAsync()
    {
        return Task.FromResult(_courses.Values.Count(c => c.IsActive));
    }

    public Task<Dictionary<string, int>> GetCoursesByDepartmentCountAsync()
    {
        var counts = _courses.Values
            .GroupBy(c => c.Department)
            .ToDictionary(g => g.Key, g => g.Count());
        return Task.FromResult(counts);
    }

    public Task<bool> CanEnrollAsync(int courseId)
    {
        if (!_courses.TryGetValue(courseId, out var course))
            return Task.FromResult(false);

        return Task.FromResult(course.IsOpenForEnrollment && course.CurrentStudents < course.MaxStudents);
    }
}
