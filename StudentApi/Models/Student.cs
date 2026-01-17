using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Major { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public decimal GPA { get; set; }

    // Optional navigation property (if future connection to other data is needed) 
    // 可選擇添加導航屬性（如果未來需要連接到其他資料）
    public List<string> Courses { get; set; } = new List<string>();
}

// DTO for creating/updating (Data Transfer Object) 
// 用於新增/更新的 DTO（Data Transfer Object）
public class CreateStudentDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Age is required")]
    [Range(16, 100, ErrorMessage = "Age must be between 16 and 100")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Major is required")]
    [StringLength(50, ErrorMessage = "Major cannot exceed 50 characters")]
    public string Major { get; set; } = string.Empty;
}

// DTO for updating 
// 用於更新的 DTO
public class UpdateStudentDto
{
    [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
    public string? Name { get; set; }

    [Range(16, 100, ErrorMessage = "Age must be between 16 and 100")]
    public int? Age { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public string? Email { get; set; }

    [StringLength(50, ErrorMessage = "Major cannot exceed 50 characters")]
    public string? Major { get; set; }

    [Range(0.0, 4.0, ErrorMessage = "GPA must be between 0.0 and 4.0")]
    public decimal? GPA { get; set; }
}

// DTO for adding courses 
// 用於添加課程的 DTO
public class AddCourseDto
{
    [Required(ErrorMessage = "Course name is required")]
    [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
    public string CourseName { get; set; } = string.Empty;
}
