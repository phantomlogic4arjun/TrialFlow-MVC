
namespace TrialFlow.Enrollment.InformedConsent.Entities;

public class InformedConsent
{
    public Guid InformedConsentId { get; set; }

    public Guid SubjectId { get; set; }

    public DateTime InformedConsentDateLocal { get; set; }

    public DateTime SystemTransactionDateUTC { get; set; }

    public byte[] Version { get; set; } = [];
}
