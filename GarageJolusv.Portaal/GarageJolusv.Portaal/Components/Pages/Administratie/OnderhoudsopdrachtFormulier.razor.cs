using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Administratie;

public partial class OnderhoudsopdrachtFormulier(IAutoAdministratieAgent agent) : ComponentBase
{
    private string? ResultMessage { get; set; }
    private bool ResultSuccess { get; set; }
    
    [SupplyParameterFromForm]
    private Onderhoudsopdracht? Onderhoudsopdracht { get; set; }

    protected override void OnInitialized()
    {
        Onderhoudsopdracht ??= new Onderhoudsopdracht();
    }
    
    protected async Task Submit()
    {
        var response = await agent.CreateOnderhoudsopdracht(Onderhoudsopdracht!);
        
        ResultMessage = response.Message;
        ResultSuccess = response.Success;
        StateHasChanged();
    }
}