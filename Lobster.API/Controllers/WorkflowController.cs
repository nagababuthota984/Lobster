using Microsoft.AspNetCore.Mvc;

namespace Lobster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkflowController : ControllerBase
{
    //TODO: Manage workflows in temporal server via this controller.
    private readonly ILogger<WorkflowController> _logger;
    public WorkflowController(ILogger<WorkflowController> logger)
    {
        _logger = logger;
    }
}
