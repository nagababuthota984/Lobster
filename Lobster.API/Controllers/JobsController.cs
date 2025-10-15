using Microsoft.AspNetCore.Mvc;

namespace Lobster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly ILogger<JobsController> _logger;
    public JobsController(ILogger<JobsController> logger)
    {
        _logger = logger;
    }
}
