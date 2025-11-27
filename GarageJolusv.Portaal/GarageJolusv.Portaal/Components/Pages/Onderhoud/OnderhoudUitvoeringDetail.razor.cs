using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Shared;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace GarageJolusv.Portaal.Components.Pages.Onderhoud;

public partial class OnderhoudUitvoeringDetail(IOnderhoudAgent onderhoudAgent): ComponentBase
{
    [Parameter] public string Kenteken { get; set; } = "21-KD-UV";
    [Parameter] public string AutoId { get; set; } = "";
    private Onderhoudsopdracht Onderhoudsopdracht { get; set; }
    private IEnumerable<Werkzaamheid> Werkzaamheden { get; set; }
    private Werkzaamheid? SelectedWerkzaamheid { get; set; }
    private Guid? SelectedWerkzaamheidId  { get; set; }
    private int Kilometerstand { get; set; } = 0;
    private Response response { get; set; }
    private UurtariefModal? modalRef;
    protected override async Task OnInitializedAsync()
    {
        Onderhoudsopdracht = await onderhoudAgent.GetOnderhoudsopdrachtAsync(Guid.Parse(AutoId));
        Kilometerstand = Onderhoudsopdracht.MonteurKilometerstand;
        Werkzaamheden = await onderhoudAgent.GetAllWerkzaamhedenAsync();
    }
    private async Task AfrondenOnderhoudsopdracht(string autoId)
    {
        if (Onderhoudsopdracht.MonteurKilometerstand > 0)
        {
            response = await onderhoudAgent.AfrondenOnderhoudsopdrachtAsync(Guid.Parse(autoId));
            StateHasChanged();  
        }
    }
    
    private void OnWerkzaamheidChanged(ChangeEventArgs e)
    {
        if (Guid.TryParse(e.Value?.ToString(), out var id))
            SelectedWerkzaamheid = Werkzaamheden.FirstOrDefault(x => x.Id == id);
    }

    private async Task VoegWerkzaamheidToe()
    {
        if (SelectedWerkzaamheid != null)
        {
            await onderhoudAgent
                .VoegWerkzaamheidToeAanOnderhoudsopdrachtAsync(
                    SelectedWerkzaamheid.Id,
                    Onderhoudsopdracht.AutoId);
            Onderhoudsopdracht = await onderhoudAgent.GetOnderhoudsopdrachtAsync(Guid.Parse(AutoId));
            SelectedWerkzaamheid = null;
            StateHasChanged();
        }
    }
    
    private async Task HandleWerkzaamheidAdd(UurtariefWerkzaamheid item)
    {
        await onderhoudAgent.VoegUurtariefWerkzaamheidToeAanOnderhoudsopdrachtAsync(item,Guid.Parse(AutoId));
        Onderhoudsopdracht = await onderhoudAgent.GetOnderhoudsopdrachtAsync(Guid.Parse(AutoId));
        SelectedWerkzaamheid = null;
        StateHasChanged();
    }
    
    private async Task UpdateKilometerStand()
    {
        await onderhoudAgent.StartGegevensToevoegenAsync(Guid.Parse(AutoId), Kilometerstand);
        Onderhoudsopdracht = await onderhoudAgent.GetOnderhoudsopdrachtAsync(Guid.Parse(AutoId));
        StateHasChanged();
    }
}
