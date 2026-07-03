using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;

namespace TmsApi.Data.Configuration;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("tms_Course");
        
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Title)
            .HasMaxLength(200) // Aligned to M6 naming standard (200 characters)
            .IsRequired();
            
        builder.Property(c => c.Code)
            .HasMaxLength(10)
            .IsRequired();
            
        // Modified for Module 6: Enforces uniqueness on the database level
        builder.HasIndex(c => c.Code)
            .IsUnique();
            
        // Added for Module 6: Configures the relationship between Course and Enrollments
        builder.HasMany(c => c.Enrollments)
            .WithOne(e => e.Course)
            .HasForeignKey(e => e.CourseId);
    }
}