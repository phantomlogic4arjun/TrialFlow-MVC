namespace TrialFlow.Enrollment.Subject.Entities;

public class NextSubjectNumber
{
    public int Id { get; set; }

    public int SubjectNumber { get; set; }

    public byte[] Version { get; set; } = [];
}