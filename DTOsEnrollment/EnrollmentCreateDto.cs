using System.ComponentModel.DataAnnotations;

namespace StudentCourseApi.DTOs.Enrollments;

public class EnrollmentCreateDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }
}