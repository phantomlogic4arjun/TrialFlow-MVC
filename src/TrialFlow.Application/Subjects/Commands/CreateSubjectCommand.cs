using NServiceBus;

namespace TrialFlow.Application.Subjects.Commands;

public sealed class CreateSubjectCommand : ICommand
{
    public const string EndpointName = "TrialFlow.Subjects";

    public Guid SubjectId { get; set; } = Guid.NewGuid();
}
