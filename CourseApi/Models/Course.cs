using System.ComponentModel.DataAnnotations;

namespace CourseApi.Models;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Credits { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxStudents { get; set; }
    public int CurrentStudents { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public decimal Price { get; set; }
    public List<string> Prerequisites { get; set; } = new List<string>();
    public List<string> Tags { get; set; } = new List<string>();

    public int AvailableSeats => MaxStudents - CurrentStudents;
    public bool IsFull => CurrentStudents >= MaxStudents;
    public bool IsOpenForEnrollment => IsActive && !IsFull && DateTime.Now < EndDate;
}

public class CreateCourseDto
{
    [Required(ErrorMessage = "Course code is required")]
    [StringLength(20, ErrorMessage = "Course code cannot exceed 20 characters")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course name is required")]
    [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Course description cannot exceed 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Credits are required")]
    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10")]
    public int Credits { get; set; }

    [Required(ErrorMessage = "Instructor is required")]
    [StringLength(50, ErrorMessage = "Instructor name cannot exceed 50 characters")]
    public string Instructor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required")]
    [StringLength(50, ErrorMessage = "Department name cannot exceed 50 characters")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Maximum students is required")]
    [Range(1, 500, ErrorMessage = "Maximum students must be between 1 and 500")]
    public int MaxStudents { get; set; }

    [Required(ErrorMessage = "Course price is required")]
    [Range(0, 100000, ErrorMessage = "Course price must be between 0 and 100000")]
    public decimal Price { get; set; }

    public List<string>? Prerequisites { get; set; }

    public List<string>? Tags { get; set; }
}

// Update course DTO
public class UpdateCourseDto
{
    [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "Course description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10")]
    public int? Credits { get; set; }

    [StringLength(50, ErrorMessage = "Instructor name cannot exceed 50 characters")]
    public string? Instructor { get; set; }

    public DateTime? EndDate { get; set; }

    [Range(1, 500, ErrorMessage = "Maximum students must be between 1 and 500")]
    public int? MaxStudents { get; set; }

    public bool? IsActive { get; set; }

    [Range(0, 100000, ErrorMessage = "Course price must be between 0 and 100000")]
    public decimal? Price { get; set; }

    public List<string>? Tags { get; set; }
}

// Student enrollment DTO
public class EnrollStudentDto
{
    [Required(ErrorMessage = "Student ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Student ID must be a positive integer")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Student name is required")]
    [StringLength(50, ErrorMessage = "Student name cannot exceed 50 characters")]
    public string StudentName { get; set; } = string.Empty;
}

// Course drop DTO
public class DropCourseDto
{
    [Required(ErrorMessage = "Student ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Student ID must be a positive integer")]
    public int StudentId { get; set; }
}
