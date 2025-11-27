using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Microsoft.AspNetCore.Mvc;
using AutoDTO = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.Auto;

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
    public IEnumerable<AutoDTO> GetAutosOpTerrein() => autoRepository.GetAutosOpTerrein().Select(a => new AutoDTO
    {
        Id = a.Id,
        Kenteken = a.Kenteken,
        NaamBestuurder = a.NaamBestuurder,
        Telefoonnummer = a.Telefoonnummer,
        Status = a.Status.ToApiStatus(),
        LeaseBedrijf = a.LeaseBedrijf?.Naam,
        Adres = a.Adres
    });
    
    [HttpPost("{id:guid}/SteekproefUitgevoerd")]
    public async Task SteekproefUitgevoerd([FromRoute] Guid id)
    {
        autoRepository.UpdateAutoStatus(id, AutoStatus.Afgemeld);
        await autoPublisher.PublishStatusChanged(id, AutoStatus.Afgemeld);
    }
    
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