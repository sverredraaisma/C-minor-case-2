namespace GarageJolusv.Portaal.Models.Onderhoud;

public class Onderhoudsopdracht
{
    public Guid AutoId { get; set; }
    public string Kenteken { get; set; }
    public string NaamEigenaar { get; set; }
    public uint Kilometerstand { get; set; }
    public string Status { get; set; }
    public uint MonteurKilometerstand { get; set; }
}
