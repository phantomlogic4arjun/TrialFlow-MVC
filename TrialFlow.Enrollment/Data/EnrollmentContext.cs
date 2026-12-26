using Microsoft.EntityFrameworkCore;
using TrialFlow.Enrollment.Subject.Entities;
using SubjectEntity = TrialFlow.Enrollment.Subject.Entities.Subject;
using ScreeningEntity = TrialFlow.Enrollment.Screening.Entities.Screening;
using InformedConsentEntity = TrialFlow.Enrollment.InformedConsent.Entities.InformedConsent;
using TrialFlow.Enrollment.Screening.Entities;

namespace TrialFlow.Enrollment.Data;

public class EnrollmentContext : DbContext
{
    public EnrollmentContext(
        DbContextOptions<EnrollmentContext> options)
        : base(options)
    {
    }

    public DbSet<SubjectEntity> Subjects => Set<SubjectEntity>();
    public DbSet<ScreeningEntity> Screenings => Set<ScreeningEntity>();
    public DbSet<InformedConsentEntity> InformedConsents => Set<InformedConsentEntity>();
    public DbSet<NextSubjectNumber> NextSubjectNumber => Set<NextSubjectNumber>();
    public DbSet<SubjectDemographics> SubjectDemographics => Set<SubjectDemographics>();
    public DbSet<ScreenSubjectRequest> ScreenSubjectRequests => Set<ScreenSubjectRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(EnrollmentContext).Assembly);
    }
}