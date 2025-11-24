using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

public record CreateOnderhoudsopdracht
{
    [StringLength(20)]
    [Required(AllowEmptyStrings = false)]
    public required string Kenteken{ get; init; }
    
    [StringLength(200)]
    [Required(AllowEmptyStrings = false)]
    public required string NaamEigenaar{ get; init; }
    public required uint Kilometerstand{ get; init; }
}