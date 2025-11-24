using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Onderhoud;

public partial class OnderhoudsopdrachtenOverzicht(IOnderhoudAgent onderhoudAgent) : ComponentBase
{
    private readonly IOnderhoudAgent _onderhoudAgent = onderhoudAgent;

    public IEnumerable<Onderhoudsopdracht> onderhoudsopdrachten { get; set; }
    public bool? ResultSuccess { get; set; } = null;

    protected override async Task OnInitializedAsync()
    {
        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();
    }

    private async Task AfrondenOnderhoudsopdracht(Guid autoId)
    {
        ResultSuccess = await _onderhoudAgent.AfrondenOnderhoudsopdrachtAsync(autoId);
        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();

        StateHasChanged();
    }
}