using System.ComponentModel.DataAnnotations;

namespace StudentCourseApi.DTOs.Courses;

public class CourseCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; }

    [MaxLength(500)]
    public string Description { get; set; }

    [Range(1, 30)]
    public int Credits { get; set; }
}
