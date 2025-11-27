using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.AspNetCore.Components;

namespace GarageJolusv.Portaal.Components.Shared;

public partial class UurtariefModal
{
    [Parameter] public Werkzaamheid? SelectedWerkzaamheid { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }
    public bool IsVisible { get; private set; }
    
    private UurtariefWerkzaamheid _model = new();

    [Parameter] public EventCallback<UurtariefWerkzaamheid> OnAdd { get; set; }

    protected override void OnParametersSet()
    {
        if (SelectedWerkzaamheid != null)
        {
            _model = new UurtariefWerkzaamheid
            {
                Werkzaamheid = SelectedWerkzaamheid,
                Uren = 0,
                Minuten = 0,
                beschrijving = ""
            };
        }
    }

    private async Task OnSubmit()
    {
        if (OnAdd.HasDelegate)
            await OnAdd.InvokeAsync(_model);

        Hide();
    }
    
    public void Show()
    {
        IsVisible = true;
        StateHasChanged();
    }

    public void Hide()
    {
        IsVisible = false;
        StateHasChanged();
        if (OnClose.HasDelegate)
            OnClose.InvokeAsync();
    }

    private void OnBackdropClick()
    {
        Hide();
    }
}