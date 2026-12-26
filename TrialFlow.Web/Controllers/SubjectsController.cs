using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrialFlow.Enrollment.Data;
using TrialFlow.Enrollment.Subject.Entities;

namespace TrialFlow.Web.Controllers;

public class SubjectsController(EnrollmentContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var subjects = await context.Subjects
            .AsNoTracking()
            .Where(x => x.Status == SubjectStatus.Screened)
            .OrderBy(x => x.SubjectNumber)
            .ToListAsync();

        return View(subjects);
    }

    [HttpGet]
public async Task<IActionResult> Details(Guid id)
{
    if (id == Guid.Empty)
    {
        return BadRequest();
    }

    var subject = await context.Subjects
        .AsNoTracking()
        .SingleOrDefaultAsync(x => x.SubjectId == id);

    if (subject is null)
    {
        return NotFound();
    }

    var demographics = await context.SubjectDemographics
        .AsNoTracking()
        .SingleOrDefaultAsync(x => x.SubjectId == id);

    var screening = await context.Screenings
        .AsNoTracking()
        .SingleOrDefaultAsync(x => x.SubjectId == id);

    var consent = await context.InformedConsents
        .AsNoTracking()
        .SingleOrDefaultAsync(x => x.SubjectId == id);

    ViewBag.Demographics = demographics;
    ViewBag.Screening = screening;
    ViewBag.Consent = consent;

    return View(subject);
}
}