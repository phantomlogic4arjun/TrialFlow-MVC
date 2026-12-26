using NServiceBus;
using TrialFlow.Application.Subjects;
using TrialFlow.Application.Subjects.Commands;
using TrialFlow.Domain.Subjects;

namespace TrialFlow.Application.Subjects.Handlers;

public class CreateSubjectHandler : IHandleMessages<CreateSubjectCommand>
{
    private readonly ISubjectRepository _subjectRepository;

    public CreateSubjectHandler(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task Handle(CreateSubjectCommand command, IMessageHandlerContext context)
    {
        // Subject number generation is handled separately.
        var subject = new Subject(command.SubjectId, string.Empty);
        await _subjectRepository.AddAsync(subject);
    }
}