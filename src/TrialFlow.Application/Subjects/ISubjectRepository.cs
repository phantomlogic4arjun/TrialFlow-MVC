using TrialFlow.Domain.Subjects;

namespace TrialFlow.Application.Subjects;

public interface ISubjectRepository
{
    Task<Subject?> GetByIdAsync(Guid subjectId);

    Task<Subject?> GetBySubjectNumberAsync(string subjectNumber);

    Task AddAsync(Subject subject);

    Task UpdateAsync(Subject subject);

    Task DeleteAsync(Subject subject);
}