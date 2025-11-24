namespace GarageJolusv.Portaal.Models.Onderhoud;

public class Onderhoudsopdracht
{
    public Guid AutoId { get; set; }
    public string Kenteken { get; set; }
    public string NaamEigenaar { get; set; }
    public uint Kilometerstand { get; set; }
}
