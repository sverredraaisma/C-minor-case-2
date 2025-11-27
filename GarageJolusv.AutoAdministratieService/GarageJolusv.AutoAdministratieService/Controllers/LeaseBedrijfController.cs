using GarageJolusv.AutoAdministratieService.Repositories;
using Microsoft.AspNetCore.Mvc;
using LeaseBedrijfDTO = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.LeaseBedrijf;

namespace GarageJolusv.AutoAdministratieService.Controllers;

[ApiController]
[Route("[controller]")]
public class LeaseBedrijfController(
    ILeaseBedrijfRepository leaseBedrijfRepository
) : ControllerBase
{
    [HttpGet("GetAll")]
    public IEnumerable<LeaseBedrijfDTO> GetAll() => leaseBedrijfRepository.GetAllLeaseBedrijven().Select( lb => new LeaseBedrijfDTO
        {
            Id = lb.Id,
            Naam = lb.Naam,
            Telefoonnummer = lb.Telefoonnummer,
            Adres = lb.Adres
        });

    [HttpGet("{id:guid}")]
    [ProducesResponseType<LeaseBedrijfDTO>(200)]
    [ProducesResponseType(404)]
    public IActionResult GetById(Guid id)
    {
        var leaseBedrijf = leaseBedrijfRepository.GetLeaseBedrijfById(id);
        if (leaseBedrijf == null) return NotFound();
        return Ok(new LeaseBedrijfDTO
        {
            Id = leaseBedrijf.Id,
            Naam = leaseBedrijf.Naam,
            Telefoonnummer = leaseBedrijf.Telefoonnummer,
            Adres = leaseBedrijf.Adres
        });
    }
}