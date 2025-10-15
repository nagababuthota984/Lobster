using Microsoft.AspNetCore.Mvc;

namespace Lobster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    //TODO: Manage jobs in temporal server via this controller.

    private readonly ILogger<JobsController> _logger;
    public JobsController(ILogger<JobsController> logger)
    {
        _logger = logger;
    }
}
