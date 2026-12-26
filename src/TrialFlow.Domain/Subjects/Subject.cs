namespace TrialFlow.Domain.Subjects;

public class Subject
{
    public Guid SubjectId { get; set; }

    public string SubjectNumber { get; set; } = string.Empty;

    public DateTime TransactionTimeInUTC { get; set; }

    private Subject() { }

    public Subject(string subjectNumber)
    {
        SubjectId = Guid.NewGuid();
        SubjectNumber = subjectNumber;
        TransactionTimeInUTC = DateTime.UtcNow;
    }

    public Subject(Guid subjectId, string subjectNumber)
    {
        if (subjectId == Guid.Empty)
        {
            throw new ArgumentException("Subject ID cannot be empty.", nameof(subjectId));
        }

        SubjectId = subjectId;
        SubjectNumber = subjectNumber;
        TransactionTimeInUTC = DateTime.UtcNow;
    }
}