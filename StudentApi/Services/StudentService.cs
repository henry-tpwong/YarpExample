using StudentApi.Models;
using StudentApi.Repositories;

namespace StudentApi.Services;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student> CreateStudentAsync(CreateStudentDto studentDto);
    Task<Student?> UpdateStudentAsync(int id, UpdateStudentDto studentDto);
    Task<bool> DeleteStudentAsync(int id);
    Task<IEnumerable<Student>> GetStudentsByMajorAsync(string major);
    Task<IEnumerable<Student>> GetTopStudentsAsync(decimal minGPA);
    Task<Student?> AddCourseAsync(int studentId, AddCourseDto addCourseDto);
}

public class StudentService(IStudentRepository studentRepository) : IStudentService
{
    public async Task<IEnumerable<Student>> GetAllStudentsAsync()
    {
        return await studentRepository.GetAllAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await studentRepository.GetByIdAsync(id);
    }

    public async Task<Student> CreateStudentAsync(CreateStudentDto studentDto)
    {
        var student = new Student
        {
            Name = studentDto.Name,
            Age = studentDto.Age,
            Email = studentDto.Email,
            Major = studentDto.Major,
            EnrollmentDate = DateTime.Now,
            GPA = 0.0M,
            Courses = new List<string>()
        };

        return await studentRepository.CreateAsync(student);
    }

    public async Task<Student?> UpdateStudentAsync(int id, UpdateStudentDto studentDto)
    {
        return await studentRepository.UpdateAsync(id, student =>
        {
            if (studentDto.Name != null)
                student.Name = studentDto.Name;

            if (studentDto.Age.HasValue)
                student.Age = studentDto.Age.Value;

            if (studentDto.Email != null)
                student.Email = studentDto.Email;

            if (studentDto.Major != null)
                student.Major = studentDto.Major;

            if (studentDto.GPA.HasValue)
                student.GPA = studentDto.GPA.Value;
        });
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        return await studentRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Student>> GetStudentsByMajorAsync(string major)
    {
        return await studentRepository.GetByMajorAsync(major);
    }

    public async Task<IEnumerable<Student>> GetTopStudentsAsync(decimal minGPA)
    {
        return await studentRepository.GetTopStudentsByGpaAsync(minGPA);
    }

    public async Task<Student?> AddCourseAsync(int studentId, AddCourseDto addCourseDto)
    {
        // Here you can add additional business logic, such as checking if the course exists, credit limits, etc.
        // Currently directly calls the Repository's add course method
        // 這里可以添加額外的業務邏輯，例如檢查課程是否存在、學分限制等
        // 目前直接調用Repository的添加課程方法
        return await studentRepository.AddCourseAsync(studentId, addCourseDto.CourseName);
    }
}
