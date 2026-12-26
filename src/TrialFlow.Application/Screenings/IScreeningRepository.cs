using TrialFlow.Domain.Screenings;

namespace TrialFlow.Application.Screenings;

public interface IScreeningRepository
{
    Task<Screening?> GetByIdAsync(Guid screeningId);

    Task<Screening?> GetBySubjectIdAsync(Guid subjectId);

    Task AddAsync(Screening screening);

    Task UpdateAsync(Screening screening);

    Task DeleteAsync(Screening screening);
}