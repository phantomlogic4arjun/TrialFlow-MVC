using NServiceBus;
using TrialFlow.Enrollment.Screening.Commands;
using TrialFlow.Web.Models.Screening;
using EnrollmentScreenSubject = TrialFlow.Enrollment.Screening.Commands.ScreenSubject;

namespace TrialFlow.Web.Composers.Screening;

public class ScreeningComposer(IMessageSession messageSession)
{
    public async Task SubmitAsync(TrialFlow.Enrollment.Screening.Commands.ScreenSubject model)
    {
        var command = new EnrollmentScreenSubject
        {
            RequestId = Guid.NewGuid(),
            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender,
            ScreeningDate = model.ScreeningDate,
            InformedConsentDateLocal = model.InformedConsentDateLocal
        };

        await messageSession.Send(command);
    }
}
