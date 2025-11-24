using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Administratie;

public partial class AutosOpTerreinPage(IAutoAdministratieAgent agent) : ComponentBase
{
    private IEnumerable<Auto> Autos { get; set; } = new List<Auto>();
    
    protected override async Task OnInitializedAsync()
    {
        Autos = await agent.GetAllAutosOpTerrein();
    }
}