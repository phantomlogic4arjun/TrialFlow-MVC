using TrialFlow.Application.Subjects;
using TrialFlow.Application.Subjects.Commands;
using TrialFlow.Application.Subjects.Handlers;
using TrialFlow.Domain.Subjects;

namespace TrialFlow.UnitTests.Subjects;

public class CreateSubjectHandlerTests
{
    [Fact]
    public async Task Handle_adds_the_subject_for_the_command_once()
    {
        var repository = new RecordingSubjectRepository();
        var handler = new CreateSubjectHandler(repository);
        var command = new CreateSubjectCommand();

        await handler.Handle(command, null!);

        var subject = Assert.Single(repository.AddedSubjects);
        Assert.Equal(command.SubjectId, subject.SubjectId);
        Assert.Equal(string.Empty, subject.SubjectNumber);
    }

    private sealed class RecordingSubjectRepository : ISubjectRepository
    {
        public List<Subject> AddedSubjects { get; } = [];

        public Task<Subject?> GetByIdAsync(Guid subjectId) =>
            throw new NotSupportedException();

        public Task<Subject?> GetBySubjectNumberAsync(string subjectNumber) =>
            throw new NotSupportedException();

        public Task AddAsync(Subject subject)
        {
            AddedSubjects.Add(subject);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Subject subject) =>
            throw new NotSupportedException();

        public Task DeleteAsync(Subject subject) =>
            throw new NotSupportedException();
    }
}
