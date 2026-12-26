
using NServiceBus;

namespace TrialFlow.Services.External.Events.Enrollment;

public class SubjectAddedToStudy : IEvent
{
    public Guid SubjectId { get; set; }

    public string SubjectNumber { get; set; } = string.Empty;

    public DateTime CreatedDateUtc { get; set; }
}
