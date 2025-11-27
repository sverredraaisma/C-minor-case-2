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
    
    [HttpGet("Afgerond")]
    public IEnumerable<Onderhoudsopdracht> GetAllAfgerondeOnderhoudsopdrachten()
    {
        _logger.LogInformation("Fetching all afgeronde onderhoudsopdrachten");
        return _onderhoudsopdrachtService.GetAllAfgerondeOnderhoudsopdrachten();
    }
    
    [HttpGet("{autoId}")]
    public Onderhoudsopdracht GetOnderhoudsopdrachtByAutoId([FromRoute] Guid autoId)
    {
        _logger.LogInformation("Fetching onderhoudsopdracht with id: {autoId}", autoId);
        return _onderhoudsopdrachtService.GetById(autoId);
    }
    
    [HttpPost("WerkzaamheidToevoegen")]
    public async Task WerkzaamheidToevoegen([FromBody] AddWerkzaamheidToOnderhoudsopdracht command)
    {
        _logger.LogInformation(
            "Received request to add werkzaamheid:{WerkzaamheidId} to onderhoudsopdracht for AutoId: {AutoId}", 
            command.WerkzaamheidId, command.AutoId);
        
        _onderhoudsopdrachtService.AddWerkzaamheidToOnderhoudsOpdracht(command.AutoId, command.WerkzaamheidId);
    }
    
    [HttpPost("UurtariefWerkzaamheidToevoegen")]
    public async Task UurtariefWerkzaamheidToevoegen([FromBody] AddUurtariefWerkzaamheidToOnderhoudsopdracht command)
    {
        _logger.LogInformation(
            "Received request to add werkzaamheid:{WerkzaamheidId} to onderhoudsopdracht for AutoId: {AutoId}", 
            command.WerkzaamheidId, command.AutoId);
        
        _onderhoudsopdrachtService.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(command);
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
    
    [HttpPost("Startgegevens/{autoId}")]
    public async Task<Response> VoegStartgegeventToe([FromRoute] Guid autoId, [FromBody] OnderhoudsopdrachtStarten onderhoudsopdracht)
    {
        _logger.LogInformation("Received request to starten onderhoudsopdracht for AutoId: {AutoId}", autoId);
        return await _onderhoudsopdrachtService.StartGegevensToevoegen(autoId, onderhoudsopdracht);
    }
}
