using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.AutoAdministratieService.Models;

public class LeaseBedrijf
{
    public Guid Id { get; set; }
    
    [StringLength(maximumLength: 100)]
    public required string Naam { get; set; }
    
    [StringLength(maximumLength: 20)]
    public required string Telefoonnummer { get; set; }
    
    [StringLength(maximumLength: 200)]
    public required string Adres { get; set; }
    
    public virtual ICollection<Auto> Autos { get; set; } = new HashSet<Auto>();
}