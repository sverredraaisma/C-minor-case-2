using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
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

    [HttpPost("Afronden/{autoId}")]
    public async Task<Response> OnderhoudsOpdrachtAfronden([FromRoute] Guid autoId)
    {
        _logger.LogInformation("Received request to afronden onderhoudsopdracht for AutoId: {AutoId}", autoId);
        return await _onderhoudsopdrachtService.OnderhoudsOpdrachtAfronden(autoId);
    }

    [HttpPost("Starten/{autoId}")]
    public async Task<Response> CreateOnderhoudsopdracht([FromRoute] Guid autoId, [FromBody] OnderhoudsopdrachtStarten onderhoudsopdracht)
    {
        _logger.LogInformation("Received request to starten onderhoudsopdracht for AutoId: {AutoId}", autoId);
        return await _onderhoudsopdrachtService.OnderhoudsOpdrachtStarten(autoId, onderhoudsopdracht);
    }
}
