using System;
using TrialFlow.Enrollment.Subject.Entities;
using SubjectEntity = TrialFlow.Enrollment.Subject.Entities.Subject;

namespace TrialFlow.Enrollment.Screening.Entities;



public class Screening
{
    public Guid ScreeningId { get; set; }

    public Guid SubjectId { get; set; }

    public DateTime ScreeningDateUtc { get; set; }

    public SubjectEntity Subject { get; set; } = null!;
}