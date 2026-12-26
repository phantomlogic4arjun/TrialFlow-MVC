using TrialFlow.Enrollment.Subject.Entities;

namespace TrialFlow.Web.Models.Screening;

public class Confirmation
{
    public string SubjectNumber { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public DateTime ScreeningDate { get; set; }

    public DateTime InformedConsentDateLocal { get; set; }
}