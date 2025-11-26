using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Pages.Onderhoud;

public partial class OnderhoudsopdrachtenOverzicht(IOnderhoudAgent onderhoudAgent) : ComponentBase
{
    private readonly IOnderhoudAgent _onderhoudAgent = onderhoudAgent;

    public IEnumerable<Onderhoudsopdracht> onderhoudsopdrachten { get; set; }
    public Response response { get; set; }


    private bool showKilometerstandInvoer = false;
    private Guid selectedAutoId;
    private StartenOnderhoudsopdrachtModel onderhoudsopdrachtStartModel = new();

    protected override async Task OnInitializedAsync()
    {
        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();
    }

    private async Task AfrondenOnderhoudsopdracht(Guid autoId)
    {
        response = await _onderhoudAgent.AfrondenOnderhoudsopdrachtAsync(autoId);

        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();
        StateHasChanged();
    }

    protected async Task StartenOnderhoudsopdracht()
    {
        response = await _onderhoudAgent.StartenOnderhoudsopdrachtAsync(
            selectedAutoId,
            Convert.ToUInt32(onderhoudsopdrachtStartModel.Kilometerstand));
        onderhoudsopdrachten = await _onderhoudAgent.GetAllOnderhoudsopdrachtenAsync();

        await HideKilometerstandInvoer();
        StateHasChanged();
    }

    private async Task ShowKilometerstandInvoer(Guid autoId)
    {
        selectedAutoId = autoId;
        showKilometerstandInvoer = true;
        await InvokeAsync(StateHasChanged);
    }

    private async Task HideKilometerstandInvoer()
    {
        selectedAutoId = Guid.Empty;
        showKilometerstandInvoer = false;
        await InvokeAsync(StateHasChanged);
    }
}