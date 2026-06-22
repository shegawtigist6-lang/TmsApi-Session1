using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;
namespace TmsApi.Data.Configuration;
public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure (EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("tms_Course");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).HasMaxLength(150).IsRequired();
        //Fix here 
        builder.Property(c =>c. Code).HasMaxLength(10).IsRequired();
        builder.HasIndex( c => c.Code);
        

    }
}