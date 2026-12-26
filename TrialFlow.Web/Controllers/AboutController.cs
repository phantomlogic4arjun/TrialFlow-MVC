using Microsoft.AspNetCore.Mvc;

namespace TrialFlow.Web.Controllers;

public class AboutController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}