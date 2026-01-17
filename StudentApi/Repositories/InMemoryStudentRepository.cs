using StudentApi.Models;

namespace StudentApi.Repositories;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task<Student?> UpdateAsync(int id, Action<Student> updateAction);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Student>> GetByMajorAsync(string major);
    Task<IEnumerable<Student>> GetTopStudentsByGpaAsync(decimal minGpa);
    Task<Student?> AddCourseAsync(int studentId, string courseName);
}


public class InMemoryStudentRepository : IStudentRepository
{
    private readonly Dictionary<int, Student> _students = new();
    private int _nextId = 1;

    public InMemoryStudentRepository()
    {
        InitializeSampleData();
    }

    private void InitializeSampleData()
    {
        var now = DateTime.Now;

        var sampleStudents = new List<Student>
        {
            new Student
            {
                Id = _nextId++,
                Name = "Zhang Xiaoming",
                Age = 20,
                Email = "xiaoming@example.com",
                Major = "Computer Science",
                EnrollmentDate = now.AddYears(-1),
                GPA = 3.8M,
                Courses = new List<string> { "Data Structures", "Algorithms", "Database Systems" }
            },
            new Student
            {
                Id = _nextId++,
                Name = "Li Meili",
                Age = 22,
                Email = "meili@example.com",
                Major = "Software Engineering",
                EnrollmentDate = now.AddMonths(-18),
                GPA = 3.5M,
                Courses = new List<string> { "Software Testing", "System Analysis", "Project Management" }
            },
            new Student
            {
                Id = _nextId++,
                Name = "Wang Jianguo",
                Age = 21,
                Email = "jianguo@example.com",
                Major = "Artificial Intelligence",
                EnrollmentDate = now.AddYears(-2),
                GPA = 3.9M,
                Courses = new List<string> { "Machine Learning", "Deep Learning", "Natural Language Processing" }
            },
            new Student
            {
                Id = _nextId++,
                Name = "Chen Xiaohua",
                Age = 19,
                Email = "xiaohua@example.com",
                Major = "Computer Science",
                EnrollmentDate = now.AddMonths(-6),
                GPA = 3.2M,
                Courses = new List<string> { "Programming Fundamentals", "Discrete Mathematics", "Computer Networks" }
            },
            new Student
            {
                Id = _nextId++,
                Name = "Lin Zhihao",
                Age = 23,
                Email = "zhihao@example.com",
                Major = "Data Science",
                EnrollmentDate = now.AddYears(-3),
                GPA = 3.7M,
                Courses = new List<string> { "Statistics", "Big Data Analytics", "Data Visualization" }
            }
        };

        foreach (var student in sampleStudents)
        {
            _students[student.Id] = student;
        }
    }

    public Task<IEnumerable<Student>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Student>>(_students.Values.OrderBy(s => s.Id));
    }

    public Task<Student?> GetByIdAsync(int id)
    {
        _students.TryGetValue(id, out var student);
        return Task.FromResult(student);
    }

    public Task<Student> CreateAsync(Student student)
    {
        student.Id = _nextId++;
        _students[student.Id] = student;
        return Task.FromResult(student);
    }

    public Task<Student?> UpdateAsync(int id, Action<Student> updateAction)
    {
        if (!_students.TryGetValue(id, out var student))
            return Task.FromResult<Student?>(null);

        updateAction(student);
        return Task.FromResult<Student?>(student);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(_students.Remove(id));
    }

    public Task<IEnumerable<Student>> GetByMajorAsync(string major)
    {
        var students = _students.Values
            .Where(s => s.Major.Equals(major, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.Name);
        return Task.FromResult<IEnumerable<Student>>(students);
    }

    public Task<IEnumerable<Student>> GetTopStudentsByGpaAsync(decimal minGpa)
    {
        var students = _students.Values
            .Where(s => s.GPA >= minGpa)
            .OrderByDescending(s => s.GPA);
        return Task.FromResult<IEnumerable<Student>>(students);
    }

    public Task<Student?> AddCourseAsync(int studentId, string courseName)
    {
        if (!_students.TryGetValue(studentId, out var student))
            return Task.FromResult<Student?>(null);

        // Check if course already exists 
        // 檢查課程是否已經存在
        if (student.Courses.Any(c => c.Equals(courseName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Student {student.Name} has already enrolled in course '{courseName}'");
        }

        // Check student course limit (e.g., maximum 10 courses) 
        // 檢查學生課程數量限制（例如最多10門課）
        const int maxCourses = 10;
        if (student.Courses.Count >= maxCourses)
        {
            throw new InvalidOperationException($"Student {student.Name} has reached the maximum limit of {maxCourses} courses");
        }

        // Add course 
        // 添加課程
        student.Courses.Add(courseName);
        return Task.FromResult<Student?>(student);
    }
}
