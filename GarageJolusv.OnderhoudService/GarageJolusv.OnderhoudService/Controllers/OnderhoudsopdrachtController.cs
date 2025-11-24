using GarageJolusv.OnderhoudService.Models;
using Microsoft.AspNetCore.Mvc;

namespace GarageJolusv.OnderhoudService.Controllers;

[ApiController]
[Route("[controller]")]
public class OnderhoudsopdrachtController : ControllerBase
{
    [HttpGet]
    public IEnumerable<Onderhoudsopdracht> GetAllOnderhoudsopdrachten()
    {
        // get all via service
    }
}
