using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Publishers;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Microsoft.AspNetCore.Mvc;

namespace GarageJolusv.AutoAdministratieService.Controllers;

[ApiController]
[Route("[controller]")]
public class AutoController(
    IAutoRepository autoRepository,
    IOnderhoudsopdrachtPublisher publisher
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
        
        string message;
        var auto = autoRepository.GetAutoByKenteken(command.Kenteken);
        if (auto == null || auto.NaamEigenaar != command.NaamEigenaar)
        {
            auto = new Auto
            {
                NaamEigenaar = command.NaamEigenaar,
                Kenteken = command.Kenteken
            };
            autoRepository.AddAuto(auto);
            
            message = "Nieuwe auto geregistreerd";
        } else message = "Bestaande auto gekoppeld";
        
        await publisher.PublishOnderhoudsopdrachtSubmitted(auto, new Onderhoudsopdracht {Kilometerstand = command.Kilometerstand});
        autoRepository.UpdateAutoStatus(auto.Id, AutoStatus.Aangemeld);
        
        return new CreateOnderhoudsopdrachtResponse
        {
            Message = message,
            Success = true
        };
    }
    
    [HttpGet("GetAutosOpTerrein")]
    public IEnumerable<Auto> GetAutosOpTerrein() => autoRepository.GetAutosOpTerrein();
}