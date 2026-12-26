using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubjectEntity = TrialFlow.Enrollment.Subject.Entities.Subject;
namespace TrialFlow.Enrollment.Data.Configuration;

public class SubjectConfiguration : IEntityTypeConfiguration<SubjectEntity>
{
    public void Configure(EntityTypeBuilder<SubjectEntity> builder)
    {
        builder.ToTable("Subjects");

        builder.HasKey(x => x.SubjectId);

        builder.Property(x => x.SubjectId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.SubjectNumber)
            .IsRequired()
            .HasMaxLength(4);

        builder.HasIndex(x => x.SubjectNumber)
            .IsUnique();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedDateUtc)
            .IsRequired();
    }
}