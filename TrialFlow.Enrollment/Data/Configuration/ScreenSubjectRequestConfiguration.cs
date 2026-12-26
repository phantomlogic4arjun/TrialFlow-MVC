using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrialFlow.Enrollment.Screening.Entities;
using ScreeningEntity = TrialFlow.Enrollment.Screening.Entities;

namespace TrialFlow.Enrollment.Data.Configuration;

public class ScreenSubjectRequestConfiguration
    : IEntityTypeConfiguration<ScreenSubjectRequest>
{
    public void Configure(EntityTypeBuilder<ScreenSubjectRequest> builder)
    {
        builder.ToTable("ScreenSubjectRequests");

        builder.HasKey(x => x.RequestId);

        builder.Property(x => x.RequestId)
            .ValueGeneratedNever();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.SubjectId)
            .IsRequired(false);

        builder.Property(x => x.ScreeningId)
            .IsRequired(false);

        builder.Property(x => x.RejectionCode)
            .HasMaxLength(100);

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.CompletedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.Version)
            .IsRowVersion();

        builder.HasOne<Subject.Entities.Subject>()
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ScreeningEntity.Screening>()
            .WithMany()
            .HasForeignKey(x => x.ScreeningId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}