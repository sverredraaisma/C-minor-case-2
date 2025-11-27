using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Shared;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Onderhoud;

public partial class FactuurDetails(IOnderhoudAgent onderhoudAgent) : ComponentBase
{
    [Parameter] public string AutoId { get; set; } = "";
    private Onderhoudsopdracht Onderhoudsopdracht { get; set; }
    private Response response { get; set; }
    protected override async Task OnInitializedAsync()
    {
        Onderhoudsopdracht = await onderhoudAgent.GetOnderhoudsopdrachtAsync(Guid.Parse(AutoId));
    }
    
}