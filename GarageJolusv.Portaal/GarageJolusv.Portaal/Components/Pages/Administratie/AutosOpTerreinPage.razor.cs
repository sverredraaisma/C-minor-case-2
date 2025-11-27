using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.Portaal.Agents;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Administratie;

public partial class AutosOpTerreinPage(IAutoAdministratieAgent agent) : ComponentBase
{
    private IEnumerable<Auto> Autos { get; set; } = new List<Auto>();
    private string? ResultMessage { get; set; }
    
    protected override async Task OnInitializedAsync()
    {
        Autos = await agent.GetAllAutosOpTerreinAsync();
    }

    private async Task SetAutoBestuurderGebeldAsync(Auto auto)
    {
        ResultMessage = null;
        if (await agent.SetAutoBestuurderGebeldAsync(auto.Id))
        {
            auto.Status = AutoStatus.BestuurderGebeld;
        }
        else
        {
            ResultMessage = "Er is iets misgegaan.";
        }
        StateHasChanged();
    }
    
    private async Task SetAutoOpgehaaldAsync(Auto auto)
    {
        ResultMessage = null;
        if (await agent.SetAutoOpgehaaldAsync(auto.Id))
        {
            auto.Status = AutoStatus.Opgehaald;
        }
        else
        {
            ResultMessage = "Er is iets misgegaan.";
        }
        StateHasChanged();
    }
    
    private async Task SetSteekproefUitgevoerdAsync(Auto auto)
    {
        ResultMessage = null;
        if (await agent.SetSteekproefUitgevoerdAsync(auto.Id))
        {
            auto.Status = AutoStatus.Afgemeld;
        }
        else
        {
            ResultMessage = "Er is iets misgegaan.";
        }
        StateHasChanged();
    }
}