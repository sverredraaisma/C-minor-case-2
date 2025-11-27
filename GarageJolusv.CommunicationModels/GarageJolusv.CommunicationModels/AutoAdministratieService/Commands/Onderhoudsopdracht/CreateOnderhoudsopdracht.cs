using System.ComponentModel.DataAnnotations;
using GarageJolusv.CommunicationModels.AutoAdministratieService.Models;

namespace GarageJolusv.CommunicationModels.AutoAdministratieService.Commands.Onderhoudsopdracht;

/// <summary>
/// Command to create een Onderhoudsopdracht on een Auto. <br/>
/// Usable on endpoint <c>/Auto/CreateOnderhoudsopdracht</c>.<br/>
/// <br/>
/// <b>Possible Responses:</b>
/// <list type="bullet">
/// <item><term>Successful: </term><description><see cref="CreateOnderhoudsopdrachtResponse"/></description></item>
/// <item><term>Error: </term><description><see cref="CreateOnderhoudsopdrachtResponse"/></description></item>
/// </list>
/// </summary>
public record CreateOnderhoudsopdracht
{
    public Guid? LeaseBedrijfId { get; init; } = null;
    
    [StringLength(20)]
    [Required(AllowEmptyStrings = false)]
    public required string Kenteken{ get; init; }
    
    [StringLength(200)]
    [Required(AllowEmptyStrings = false)]
    public required string NaamEigenaar{ get; init; }
    
    [StringLength(200)]
    [Required(AllowEmptyStrings = false)]
    public required string Adres{ get; init; }

    [StringLength(20)]
    [Required(AllowEmptyStrings = false)]
    public required string Telefoonnummer { get; init; } = "";
    
    public required uint Kilometerstand{ get; init; }

    [Required(AllowEmptyStrings = false)] 
    public required string Merk { get; init; } = "";
    
    [Required(AllowEmptyStrings = false)]

    public required string Type { get; init; } = "";

    public required MotorTypes MotorType { get; init; } = MotorTypes.Benzine;
    public required string Onderhoudsomschrijving { get; init; } = "";
    public bool IsApkKeuring { get; init; } = false;
}