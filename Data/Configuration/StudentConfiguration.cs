using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;
namespace TmsApi.Data.Configuration;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("tms_student");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(s => s.RegistrationNumber).IsUnique();
        builder.Property<byte>("Version")
        .IsRowVersion(); //this line is used for Concurrency control
        builder.Property<DateTime>("LastUpdated")
        .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property<uint>("Version")
        .IsRowVersion();

        builder.HasQueryFilter(s => s.IsDeleted == true);
    }
}