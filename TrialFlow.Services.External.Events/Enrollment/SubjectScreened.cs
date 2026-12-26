
using NServiceBus;

namespace TrialFlow.Services.External.Events.Enrollment;

public class SubjectScreened : IEvent
{
    public Guid SubjectId { get; set; }

    public string SubjectNumber { get; set; } = string.Empty;

    public Guid ScreeningId { get; set; }

    public DateTime ScreeningDateUtc { get; set; }
}
