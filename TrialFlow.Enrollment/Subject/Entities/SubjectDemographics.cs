namespace TrialFlow.Enrollment.Subject.Entities;

public class SubjectDemographics
{
    public Guid SubjectDemographicsId { get; set; }

    public Guid SubjectId { get; set; }

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public byte[] Version { get; set; } = [];
}