
using TrialFlow.Enrollment.Screening.Commands;

namespace TrialFlow.Enrollment.Screening.Validation;

public static class ScreenSubjectValidator
{
    public static (string Code, string Reason)? Validate(
        ScreenSubject message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.DateOfBirth == default)
            return ("DATE_OF_BIRTH_REQUIRED", "Date of birth is required.");

        if (message.DateOfBirth.Date > DateTime.UtcNow.Date)
            return ("DATE_OF_BIRTH_IN_FUTURE", "Date of birth cannot be in the future.");

        if (message.ScreeningDate == default)
            return ("SCREENING_DATE_REQUIRED", "Screening date is required.");

        if (message.ScreeningDate.Date < message.DateOfBirth.Date)
            return ("SCREENING_DATE_BEFORE_BIRTH", "Screening date cannot be before date of birth.");

        if (message.InformedConsentDateLocal == default)
            return ("CONSENT_DATE_REQUIRED", "Informed consent date is required.");

        if (!Enum.IsDefined(message.Gender))
            return ("INVALID_GENDER", "A valid gender value is required.");

        return null;
    }
}
