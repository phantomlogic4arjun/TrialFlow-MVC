using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScreeningEntity = TrialFlow.Enrollment.Screening.Entities.Screening;

namespace TrialFlow.Enrollment.Data.Configuration;

public class ScreeningConfiguration
    : IEntityTypeConfiguration<ScreeningEntity>
{
    public void Configure(EntityTypeBuilder<ScreeningEntity> builder)
    {
        builder.ToTable("Screenings");

        builder.HasKey(x => x.ScreeningId);

        builder.Property(x => x.ScreeningId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ScreeningDateUtc)
            .IsRequired();

        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.SubjectId)
            .IsRequired();
    }
}