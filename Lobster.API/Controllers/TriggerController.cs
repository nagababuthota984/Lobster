using Microsoft.AspNetCore.Mvc;

namespace Lobster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TriggerController : ControllerBase
{
    private readonly ILogger<TriggerController> _logger;
    public TriggerController(ILogger<TriggerController> logger)
    {
        _logger = logger;
    }

    
    
}
