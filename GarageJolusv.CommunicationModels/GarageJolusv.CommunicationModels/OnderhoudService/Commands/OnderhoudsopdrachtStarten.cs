namespace GarageJolusv.CommunicationModels.OnderhoudService.Commands;

/// <summary>
/// Command om een onderhoudsopdracht te starten voor een auto.
/// Usable on endpoint <c>/Onderhoudsopdracht/Starten</c>.
/// </summary>
public class OnderhoudsopdrachtStarten
{
    public uint MonteurKilometerstand { get; set; }
}
