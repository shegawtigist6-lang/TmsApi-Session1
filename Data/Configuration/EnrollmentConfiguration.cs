using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;
namespace TmsApi.Data.Configuration;
public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure (EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("tms_Enrollment");
        builder.HasKey(e => e.Id);
        //Todo: configurationFKs and relationships 
        builder.HasOne(e => e.Student)
        .WithMany(s =>s.Enrollments)
        .HasForeignKey(e => e.StudentId);
        builder.HasOne (e => e.Course)
        .WithMany(c => c.Enrollments)
       .HasForeignKey(e =>e.CourseId)
       .OnDelete(DeleteBehavior.Restrict); //Retaining our previous setup

    }
}