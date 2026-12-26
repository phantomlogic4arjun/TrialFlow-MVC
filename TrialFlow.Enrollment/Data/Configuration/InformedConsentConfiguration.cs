
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InformedConsentEntity = TrialFlow.Enrollment.InformedConsent.Entities.InformedConsent;

namespace TrialFlow.Enrollment.Data.Configuration;

public class InformedConsentConfiguration
    : IEntityTypeConfiguration<InformedConsentEntity>
{
    public void Configure(EntityTypeBuilder<InformedConsentEntity> builder)
    {
        builder.ToTable("InformedConsents");

        builder.HasKey(x => x.InformedConsentId);

        builder.Property(x => x.InformedConsentId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.SubjectId)
            .IsRequired();

        builder.Property(x => x.InformedConsentDateLocal)
            .IsRequired();

        builder.Property(x => x.SystemTransactionDateUTC)
            .IsRequired();

        builder.Property(x => x.Version)
            .IsRowVersion();

        builder.HasOne<TrialFlow.Enrollment.Subject.Entities.Subject>()
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
