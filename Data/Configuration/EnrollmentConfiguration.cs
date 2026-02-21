using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentCourseApi.Models;

namespace StudentCourseApi.Data.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EnrolledAt)
               .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(e => new { e.StudentId, e.CourseId })
               .IsUnique(); // Prevent duplicate enrollments
    }
}
