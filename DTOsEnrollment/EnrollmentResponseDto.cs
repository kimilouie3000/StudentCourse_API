namespace StudentCourseApi.DTOs.Enrollments;

public class EnrollmentResponseDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public int CourseId { get; set; }
    public string CourseTitle { get; set; }
    public DateTime EnrolledAt { get; set; }
}
