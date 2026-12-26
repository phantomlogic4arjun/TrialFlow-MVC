using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrialFlow.Enrollment.Subject.Entities;

namespace TrialFlow.Enrollment.Data.Configuration;

public class NextSubjectNumberConfiguration
    : IEntityTypeConfiguration<NextSubjectNumber>
{
    public void Configure(EntityTypeBuilder<NextSubjectNumber> builder)
    {
        builder.ToTable("NextSubjectNumber", table =>
        {
            table.HasCheckConstraint(
                "CK_NextSubjectNumber_SingleRow",
                "[Id] = 1");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.HasData(new NextSubjectNumber
        {
            Id = 1,
            SubjectNumber = 1
        });

        builder.Property(x => x.SubjectNumber)
            .IsRequired();

        builder.Property(x => x.Version)
            .IsRowVersion();
    }
}