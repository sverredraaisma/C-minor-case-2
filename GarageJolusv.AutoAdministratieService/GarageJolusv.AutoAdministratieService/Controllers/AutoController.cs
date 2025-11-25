using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Microsoft.AspNetCore.Mvc;

namespace GarageJolusv.AutoAdministratieService.Controllers;

[ApiController]
[Route("[controller]")]
public class AutoController(
    IAutoRepository autoRepository,
    IOnderhoudsopdrachtService onderhoudsopdrachtService,
    IAutoPublisher autoPublisher
    ) : ControllerBase
{
    [HttpPost("CreateOnderhoudsopdracht")]
    public async Task<CreateOnderhoudsopdrachtResponse> CreateOnderhoudsopdracht([FromBody] CreateOnderhoudsopdracht command)
    {
        if (ModelState.IsValid == false) return new CreateOnderhoudsopdrachtResponse
        {
            Message = "Verzoek is ongeldig.",
            Success = false
        };
        
        return new CreateOnderhoudsopdrachtResponse
        {
            Message = await onderhoudsopdrachtService.HandleNewOnderhoudsopdrachtRequest(command),
            Success = true
        };
    }
    
    [HttpGet("GetAutosOpTerrein")]
    public IEnumerable<Auto> GetAutosOpTerrein() => autoRepository.GetAutosOpTerrein();
    
    [HttpPost("{id:guid}/BestuurderGebeld")]
    public async Task AutoBestuurderGebeld([FromRoute] Guid id)
    {
        autoRepository.UpdateAutoStatus(id, AutoStatus.BestuurderGebeld);
        await autoPublisher.PublishStatusChanged(id, AutoStatus.BestuurderGebeld);
    }
    
    [HttpPost("{id:guid}/Opgehaald")]
    public async Task AutoOpgehaald([FromRoute] Guid id)
    {
        autoRepository.UpdateAutoStatus(id, AutoStatus.InSysteem);
        await autoPublisher.PublishStatusChanged(id, AutoStatus.InSysteem);
    }
}