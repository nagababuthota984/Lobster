using Microsoft.AspNetCore.Mvc;

namespace Lobster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TriggerController : ControllerBase
{

    //TODO: Trigger jobs in temporal server via this controller.


    private readonly ILogger<TriggerController> _logger;
    public TriggerController(ILogger<TriggerController> logger)
    {
        _logger = logger;
    }

    
    
}
