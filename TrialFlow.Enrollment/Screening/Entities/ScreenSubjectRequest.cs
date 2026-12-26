namespace TrialFlow.Enrollment.Screening.Entities;

public class ScreenSubjectRequest
{
    public Guid RequestId { get; set; }

    public ScreeningRequestStatus Status { get; set; }

    public Guid? SubjectId { get; set; }

    public Guid? ScreeningId { get; set; }

    public string? RejectionCode { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public byte[] Version { get; set; } = [];
}