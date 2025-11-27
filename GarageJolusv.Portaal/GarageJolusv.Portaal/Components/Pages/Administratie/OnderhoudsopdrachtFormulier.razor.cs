using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Administratie;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Administratie;

public partial class OnderhoudsopdrachtFormulier(IAutoAdministratieAgent agent, ILeaseBedrijfAgent leaseBedrijfAgent) : ComponentBase
{
    private string? ResultMessage { get; set; }
    private bool ResultSuccess { get; set; }
    
    [SupplyParameterFromForm]
    private Onderhoudsopdracht? Onderhoudsopdracht { get; set; }
    
    [Parameter] public IEnumerable<LeaseBedrijf> LeaseBedrijven { get; set; } = new List<LeaseBedrijf>();

    protected override async Task OnInitializedAsync()
    {
        Onderhoudsopdracht ??= new Onderhoudsopdracht();
        LeaseBedrijven = await leaseBedrijfAgent.GetAllLeaseBedrijvenAsync();
        StateHasChanged();
    }
    
    protected async Task SubmitAsync()
    {
        var response = await agent.CreateOnderhoudsopdrachtAsync(Onderhoudsopdracht!);
        
        ResultMessage = response.Message;
        ResultSuccess = response.Success;
        StateHasChanged();
    }
}