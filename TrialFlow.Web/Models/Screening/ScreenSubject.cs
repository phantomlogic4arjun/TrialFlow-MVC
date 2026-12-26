using TrialFlow.Enrollment.Subject.Entities;

namespace TrialFlow.Web.Models.Screening;

public class ScreenSubject
{
    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public DateTime ScreeningDate { get; set; }

    public DateTime InformedConsentDateLocal { get; set; }
}
