using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Administratie;

public partial class AutosOpTerreinPage(IAutoAdministratieAgent agent) : ComponentBase
{
    private IEnumerable<Auto> Autos { get; set; } = new List<Auto>();
    private string? ResultMessage { get; set; }
    
    protected override async Task OnInitializedAsync()
    {
        Autos = await agent.GetAllAutosOpTerrein();
    }

    private async Task SetAutoBestuurderGebeld(Auto auto)
    {
        ResultMessage = null;
        if (await agent.SetAutoBestuurderGebeld(auto.Id))
        {
            auto.Status = AutoStatus.BestuurderGebeld;
        }
        else
        {
            ResultMessage = "Er is iets misgegaan.";
        }
        StateHasChanged();
    }
    
    private async Task SetAutoOpgehaald(Auto auto)
    {
        ResultMessage = null;
        if (await agent.SetAutoOpgehaald(auto.Id))
        {
            auto.Status = AutoStatus.Opgehaald;
        }
        else
        {
            ResultMessage = "Er is iets misgegaan.";
        }
        StateHasChanged();
    }
}