using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Onderhoud;

public partial class FactuurOpdrachtenOverzicht(IOnderhoudAgent onderhoudAgent, NavigationManager Navigation)  : ComponentBase
{
    private readonly IOnderhoudAgent _onderhoudAgent = onderhoudAgent;

    public IEnumerable<Onderhoudsopdracht> onderhoudsopdrachten { get; set; }
    
    protected override async Task OnInitializedAsync()
    {
        onderhoudsopdrachten = await _onderhoudAgent.GetAllAfgerondeOnderhoudsopdrachtenAsync();
        
    }

    private void HandleNavigateToOnderhoud(Guid autoId, string kenteken)
    {
        var id = autoId.ToString();
        Navigation.NavigateTo($"/Factuur/{id}", replace: true);
    }
}