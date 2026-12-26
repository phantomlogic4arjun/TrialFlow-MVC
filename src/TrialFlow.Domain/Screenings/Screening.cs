namespace TrialFlow.Domain.Screenings;

public class Screening
{
    public Guid ScreeningId { get; set; }

    public Guid SubjectId { get; set; }

    public ScreeningStatus Status { get; set; }

    public DateTime TransactionTimeInUTC { get; set; }

    private Screening()
    {
        // Required by Entity Framework Core.
    }

    public Screening(Guid subjectId, ScreeningStatus status)
    {
        ScreeningId = Guid.NewGuid();
        SubjectId = subjectId;
        Status = status;
        TransactionTimeInUTC = DateTime.UtcNow;
    }
}