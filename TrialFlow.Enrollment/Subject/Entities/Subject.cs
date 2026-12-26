namespace TrialFlow.Enrollment.Subject.Entities;

public class Subject
{
    public Guid SubjectId { get; set; }

    public string SubjectNumber { get; set; } = string.Empty;

    public SubjectStatus Status { get; set; }

    public DateTime CreatedDateUtc { get; set; }
}