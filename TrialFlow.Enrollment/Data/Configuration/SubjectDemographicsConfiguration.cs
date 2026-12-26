
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubjectEntity = TrialFlow.Enrollment.Subject.Entities.Subject;
using TrialFlow.Enrollment.Subject.Entities;


namespace TrialFlow.Enrollment.Data.Configuration;

public class SubjectDemographicsConfiguration
    : IEntityTypeConfiguration<SubjectDemographics>
{
    public void Configure(EntityTypeBuilder<SubjectDemographics> builder)
    {
        builder.ToTable("SubjectDemographics");

        builder.HasKey(x => x.SubjectDemographicsId);

        builder.Property(x => x.SubjectDemographicsId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.SubjectId)
            .IsRequired();

        builder.HasIndex(x => x.SubjectId)
            .IsUnique();

        builder.Property(x => x.DateOfBirth)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Gender)
            .IsRequired();

        builder.Property(x => x.Version)
            .IsRowVersion();

        builder.HasOne<SubjectEntity>()
            .WithOne()
            .HasForeignKey<SubjectDemographics>(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
