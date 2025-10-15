using Microsoft.AspNetCore.Mvc;

namespace Lobster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SchedulesController : ControllerBase
{
    //TODO: Manage schedules in temporal server via this controller.
    private readonly ILogger<SchedulesController> _logger;
    public SchedulesController(ILogger<SchedulesController> logger)
    {
        _logger = logger;
    }
}
