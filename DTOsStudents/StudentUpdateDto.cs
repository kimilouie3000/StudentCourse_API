using System.ComponentModel.DataAnnotations;

namespace StudentCourseApi.DTOs.Students;

public class StudentCreateDtos
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public DateTime DateOfBirth { get; set; }
}
