
using System;
using NServiceBus;
using TrialFlow.Enrollment.Subject.Entities;

namespace TrialFlow.Enrollment.Screening.Commands;

public class ScreenSubject : ICommand
{
    public Guid RequestId { get; set; }

    public DateTime ScreeningDate { get; set; }

    public DateTime InformedConsentDateLocal { get; set; }

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }
}
