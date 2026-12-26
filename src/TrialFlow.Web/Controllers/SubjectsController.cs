using Microsoft.AspNetCore.Mvc;
using NServiceBus;
using TrialFlow.Application.Subjects.Commands;

namespace TrialFlow.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController(IMessageSession messageSession) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create()
    {
        var command = new CreateSubjectCommand();
        var sendOptions = new SendOptions();
        sendOptions.SetDestination(CreateSubjectCommand.EndpointName);

        await messageSession.Send(command, sendOptions);

        return Accepted(new { subjectId = command.SubjectId });
    }
}
