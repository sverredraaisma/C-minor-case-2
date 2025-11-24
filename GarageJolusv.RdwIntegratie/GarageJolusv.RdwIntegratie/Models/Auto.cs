using System.ComponentModel.DataAnnotations;

namespace GarageJolusv.RdwIntegratie.Models;

public class Auto
{
    public Guid Id { get; set; }
    [StringLength(maximumLength: 200)]
    public required string NaamEigenaar { get; set; }
    [StringLength(maximumLength: 20)]
    public required string Kenteken { get; set; }
}