// Stryker disable all
using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.OnderhoudService.Models;

public class Onderhoudsopdracht
{
    public int Id { get; set; }

    // Car information
    [Required]
    public required Guid AutoId { get; init; }

    [Required, StringLength(20), MinLength(1)]
    public required string Kenteken { get; init; }

    [Required, MinLength(1)]
    public required string NaamEigenaar { get; init; }

    [Required, StringLength(20)]
    public required string Telefoonnummer { get; init; }

    [Required]
    public required string Merk { get; init; }

    [Required]
    public required string Type { get; init; }

    [Required]
    public required string MotorType { get; init; }

    [Required]
    public required uint Kilometerstand { get; init; }

    [Required]
    public required string Onderhoudsomschrijving { get; init; }

    // Maintenance details
    public bool IsApkKeuring { get; init; } = false;

    public uint MonteurKilometerstand { get; set; } = 0;

    public OnderhoudsopdrachtStatus Status { get; set; } = OnderhoudsopdrachtStatus.NietGestart;

    // Navigation properties
    public ICollection<Werkzaamheid> Werkzaamheden { get; set; } = new List<Werkzaamheid>();
    public ICollection<UurtariefWerkzaamheid> UurtariefWerkzaamheden { get; set; } = new List<UurtariefWerkzaamheid>();
    
    // Concurrency
    [Timestamp]
    public byte[]? RowVersion { get; set; }
    public DateTime InsertedAt { get; set; }
}