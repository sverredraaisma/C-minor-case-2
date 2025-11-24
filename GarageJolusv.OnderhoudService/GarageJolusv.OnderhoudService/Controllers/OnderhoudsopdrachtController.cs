using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.AspNetCore.Mvc;

namespace GarageJolusv.OnderhoudService.Controllers;

[ApiController]
[Route("[controller]")]
public class OnderhoudsopdrachtController : ControllerBase
{
    private readonly IOnderhoudsopdrachtService _onderhoudsopdrachtService;
    private readonly ILogger<OnderhoudsopdrachtController> _logger;

    public OnderhoudsopdrachtController(IOnderhoudsopdrachtService onderhoudsopdrachtService, ILogger<OnderhoudsopdrachtController> logger)
    {
        _onderhoudsopdrachtService = onderhoudsopdrachtService;
        _logger = logger;
    }

    [HttpGet]
    public IEnumerable<Onderhoudsopdracht> GetAllOnderhoudsopdrachten()
    {
        _logger.LogInformation("Fetching all onderhoudsopdrachten");
        return _onderhoudsopdrachtService.GetAllOnderhoudsopdrachten();
    }

    [HttpPost("afronden/{autoId}")]
    public async Task OnderhoudsOpdrachtAfronden([FromRoute] Guid autoId)
    {
        _logger.LogInformation("Received request to afronden onderhoudsopdracht for AutoId: {AutoId}", autoId);
        await _onderhoudsopdrachtService.OnderhoudsOpdrachtAfronden(autoId);
    }
}
