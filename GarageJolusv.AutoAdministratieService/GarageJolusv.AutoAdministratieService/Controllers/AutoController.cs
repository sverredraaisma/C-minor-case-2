using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Repositories;
using GarageJolusv.AutoAdministratieService.Services;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;
using Microsoft.AspNetCore.Mvc;

namespace GarageJolusv.AutoAdministratieService.Controllers;

[ApiController]
[Route("[controller]")]
public class AutoController(
    IAutoRepository autoRepository,
    IOnderhoudsopdrachtService onderhoudsopdrachtService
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
}