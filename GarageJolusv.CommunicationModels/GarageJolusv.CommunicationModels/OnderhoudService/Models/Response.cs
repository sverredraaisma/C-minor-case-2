using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarageJolusv.CommunicationModels.OnderhoudService.Models;

/// <summary>
/// Basis response model voor alle commands. <br/>
/// <b>Response from endpoint:</b>
/// <list type="bullet">
///     <item>/Onderhoudsopdracht/Starten/{autoId}</item>
///     <item>/Onderhoudsopdracht/Afronden/{autoId}</item>
/// </list>
/// </summary>
public class Response
{
    /// <summary>
    /// A message to display to the user
    /// </summary>
    public string Message { get; set; }
    /// <summary>
    /// If the command completed successfully or not
    /// </summary>
    public bool Success { get; set; }
}
