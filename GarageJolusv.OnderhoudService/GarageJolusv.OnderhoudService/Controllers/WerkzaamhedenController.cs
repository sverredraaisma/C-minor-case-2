using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Services;
using Microsoft.AspNetCore.Mvc;

namespace GarageJolusv.OnderhoudService.Controllers;

[ApiController]
[Route("[controller]")]
public class WerkzaamhedenController: ControllerBase
{
    private readonly IWerkzaamheidService _werkzaamheidService;
    private readonly ILogger<WerkzaamhedenController> _logger;
    
    public WerkzaamhedenController(IWerkzaamheidService onderhoudsopdrachtService, ILogger<WerkzaamhedenController> logger)
    {
        _werkzaamheidService = onderhoudsopdrachtService;
        _logger = logger;
    }
    
    [HttpGet]
    public IEnumerable<Werkzaamheid> GetAllWerkzaamheden()
    {
        _logger.LogInformation("Fetching all werkzaamheden");
        return _werkzaamheidService.GetAllWerkzaamheden();
    }
}