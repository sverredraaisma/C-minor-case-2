using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Onderhoud;

public partial class OnderhoudsopdrachtenOverzicht(IOnderhoudAgent onderhoudAgent, NavigationManager Navigation) : ComponentBase
{
    private readonly IOnderhoudAgent _onderhoudAgent = onderhoudAgent;

    public IEnumerable<Onderhoudsopdracht> onderhoudsopdrachten { get; set; }
    public Response response { get; set; }


    private bool showKilometerstandInvoer = false;
    private StartenOnderhoudsopdrachtModel onderhoudsopdrachtStartModel = new();

    protected override async Task OnInitializedAsync()
    {
        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();
    }

    private void HandleNavigateToOnderhoud(Guid autoId, string kenteken)
    {
        var id = autoId.ToString();
        Navigation.NavigateTo($"/Onderhoud/{kenteken}/{id}", replace: true);
    }
    
    protected async Task StartenOnderhoudsopdracht(Guid autoId)
    {
        response = await _onderhoudAgent.StartenOnderhoudsopdrachtAsync(
            autoId,
            Convert.ToUInt32(onderhoudsopdrachtStartModel.Kilometerstand));
        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();

        StateHasChanged();
    }

}