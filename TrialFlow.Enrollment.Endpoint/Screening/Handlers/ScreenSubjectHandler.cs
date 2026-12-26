
using Microsoft.EntityFrameworkCore;
using NServiceBus;
using TrialFlow.Enrollment.Data;
using TrialFlow.Enrollment.Screening.Commands;
using TrialFlow.Enrollment.Screening.Entities;
using TrialFlow.Enrollment.Screening.Validation;
using TrialFlow.Enrollment.Subject.Entities;
using TrialFlow.Services.External.Events.Enrollment;

using SubjectEntity = TrialFlow.Enrollment.Subject.Entities.Subject;
using DemographicsEntity = TrialFlow.Enrollment.Subject.Entities.SubjectDemographics;
using ConsentEntity = TrialFlow.Enrollment.InformedConsent.Entities.InformedConsent;
using ScreeningEntity = TrialFlow.Enrollment.Screening.Entities.Screening;

namespace TrialFlow.Enrollment.Endpoint.Screening.Handlers;

public class ScreenSubjectHandler(EnrollmentContext context)
    : IHandleMessages<ScreenSubject>
{
    public async Task Handle(
        ScreenSubject message,
        IMessageHandlerContext messageContext)
    {
        if (message.RequestId == Guid.Empty)
        {
            throw new ArgumentException("RequestId is required.");
        }

        // Check whether this request has already been processed.
        var existingRequest = await context.ScreenSubjectRequests
            .SingleOrDefaultAsync(
                x => x.RequestId == message.RequestId,
                messageContext.CancellationToken);

        if (existingRequest is not null)
        {
            // Do not process the same request twice.
            return;
        }

        // Create the request tracking record.
        var request = new ScreenSubjectRequest
        {
            RequestId = message.RequestId,
            Status = ScreeningRequestStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        context.ScreenSubjectRequests.Add(request);

        // Validate the business request.
        var validationResult = ScreenSubjectValidator.Validate(message);

        if (validationResult.HasValue)
        {
            request.Status = ScreeningRequestStatus.Rejected;
            request.RejectionCode = validationResult.Value.Code;
            request.RejectionReason = validationResult.Value.Reason;
            request.CompletedAtUtc = DateTime.UtcNow;

            return;
        }

        // Allocate the next subject number.
        var counter = await context.NextSubjectNumber
            .SingleAsync(
                x => x.Id == 1,
                messageContext.CancellationToken);

        if (counter.SubjectNumber > 9999)
        {
            throw new InvalidOperationException(
                "Maximum subject number has been reached.");
        }

        var subjectNumber = counter.SubjectNumber.ToString("D4");

        counter.SubjectNumber++;

        // Generate system-controlled values.
        var subjectId = Guid.NewGuid();
        var screeningId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        // Create Subject.
        var subject = new SubjectEntity
        {
            SubjectId = subjectId,
            SubjectNumber = subjectNumber,
            Status = SubjectStatus.Screened,
            CreatedDateUtc = now
        };

        // Create SubjectDemographics.
        var demographics = new DemographicsEntity
        {
            SubjectDemographicsId = Guid.NewGuid(),
            SubjectId = subjectId,
            DateOfBirth = message.DateOfBirth,
            Gender = message.Gender
        };

        // Create Screening.
        var screening = new ScreeningEntity
        {
            ScreeningId = screeningId,
            SubjectId = subjectId,
            ScreeningDateUtc = message.ScreeningDate
        };

        // Create InformedConsent.
        var informedConsent = new ConsentEntity
        {
            InformedConsentId = Guid.NewGuid(),
            SubjectId = subjectId,
            InformedConsentDateLocal = message.InformedConsentDateLocal,
            SystemTransactionDateUTC = now
        };

        context.Subjects.Add(subject);
        context.SubjectDemographics.Add(demographics);
        context.Screenings.Add(screening);
        context.InformedConsents.Add(informedConsent);

        // Record the completed request outcome.
        request.Status = ScreeningRequestStatus.Completed;
        request.SubjectId = subjectId;
        request.ScreeningId = screeningId;
        request.CompletedAtUtc = now;

        // Publish integration events through the Outbox.
        await messageContext.Publish(new SubjectAddedToStudy
        {
            SubjectId = subjectId,
            SubjectNumber = subjectNumber,
            CreatedDateUtc = now
        });

        await messageContext.Publish(new SubjectScreened
        {
            SubjectId = subjectId,
            SubjectNumber = subjectNumber,
            ScreeningId = screeningId,
            ScreeningDateUtc = message.ScreeningDate
        });
    }
}

