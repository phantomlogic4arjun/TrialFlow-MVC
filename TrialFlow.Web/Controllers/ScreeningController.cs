
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NServiceBus;
using TrialFlow.Enrollment.Data;
using TrialFlow.Enrollment.Screening.Entities;
using TrialFlow.Web.Models.Screening;
using EnrollmentScreenSubject =
    TrialFlow.Enrollment.Screening.Commands.ScreenSubject;

namespace TrialFlow.Web.Controllers;


public class ScreeningController(
    IMessageSession messageSession, EnrollmentContext context) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new ScreenSubject());
    }

    // Register: validate and display the review page.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(ScreenSubject model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        return View("Review", model);
    }

    // Back: return to the screening form.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ScreenSubject model)
    {
        return View("Index", model);
    }

    // Confirm: send the actual Enrollment command.
    // Confirm: send the Enrollment command and show processing.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(ScreenSubject model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var requestId = Guid.NewGuid();

        var command = new EnrollmentScreenSubject
        {
            RequestId = requestId,
            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender,
            ScreeningDate = model.ScreeningDate,
            InformedConsentDateLocal = model.InformedConsentDateLocal
        };

        await messageSession.Send(command);

        return RedirectToAction(
            nameof(Processing),
            new { requestId });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(Guid requestId)
    {
        if (requestId == Guid.Empty)
        {
            return BadRequest();
        }

        var request = await context.ScreenSubjectRequests
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.RequestId == requestId);

        if (request is null ||
            request.Status != ScreeningRequestStatus.Completed ||
            request.SubjectId is null ||
            request.ScreeningId is null)
        {
            return NotFound();
        }

        var subject = await context.Subjects
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.SubjectId == request.SubjectId);

        var demographics = await context.SubjectDemographics
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.SubjectId == request.SubjectId);

        var screening = await context.Screenings
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.ScreeningId == request.ScreeningId);

        var consent = await context.InformedConsents
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.SubjectId == request.SubjectId);

        if (subject is null ||
            demographics is null ||
            screening is null ||
            consent is null)
        {
            return NotFound();
        }

        var model = new Confirmation
        {
            SubjectNumber = subject.SubjectNumber,
            DateOfBirth = demographics.DateOfBirth,
            Gender = demographics.Gender,
            ScreeningDate = screening.ScreeningDateUtc,
            InformedConsentDateLocal = consent.InformedConsentDateLocal
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Processing(Guid requestId)
    {
        if (requestId == Guid.Empty)
        {
            return BadRequest();
        }

        return View(model: requestId);
    }

    [HttpGet]
    public async Task<IActionResult> Status(Guid requestId)
    {
        if (requestId == Guid.Empty)
        {
            return BadRequest();
        }

        var request = await context.ScreenSubjectRequests
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.RequestId == requestId);

        if (request is null)
        {
            return Json(new
            {
                status = "NotObserved"
            });
        }

        return Json(new
        {
            status = request.Status.ToString(),
            request.SubjectId,
            request.ScreeningId,
            request.RejectionCode,
            request.RejectionReason,
            request.CompletedAtUtc
        });
    }
}


