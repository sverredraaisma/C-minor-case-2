using System.Text;
using System.Xml;
using System.Xml.Linq;
using GarageJolusv.CommunicationModels.OnderhoudService.Events;
using GarageJolusv.RdwIntegratie.Models;
using GarageJolusv.RdwIntegratie.Repositories;

namespace GarageJolusv.RdwIntegratie.Services;

public class FileStorageService(
    IRegistratieRepository registratieRepository, 
    ILogger<FileStorageService> logger): IFileStorageService
{
    private readonly string _registratieVerzoekenPath = Environment.GetEnvironmentVariable("VerzoekenPath") ?? "./verzoeken";
    private readonly string _registratieReactiesPath = Environment.GetEnvironmentVariable("ReactiesPath") ?? "./reacties";
    
    public Guid SaveRegistrationFile(XDocument document, OnderhoudsopdrachtAfgerond eventArgs)
    {
        EnsureDirectoryExists(_registratieVerzoekenPath);
        var registratieVerzoek = BuildRegistratieVerzoekModel(eventArgs);

        string fullPath = Path.Combine(_registratieVerzoekenPath, registratieVerzoek.FilePath);
        logger.LogInformation("Saving file at {path}", fullPath);
        SaveDocument(document, fullPath);
        
        registratieRepository.SaveRegistratieVerzoek(registratieVerzoek);

        return registratieVerzoek.Id;
    }

    public void SaveAanvraagReactieFile(XDocument document, OnderhoudsopdrachtAfgerond eventArg, Guid registrationId, bool resultaat)
    {
        EnsureDirectoryExists(_registratieReactiesPath);
        
        var registratieReactie =  BuildRegistratieReactieModel(eventArg, registrationId,  resultaat);
        
        string fullPath = Path.Combine(_registratieReactiesPath, registratieReactie.FilePath);
        logger.LogInformation("Saving file at {path}", fullPath);
        SaveDocument(document, fullPath);
        
        registratieRepository.SaveRegistratieReactie(registratieReactie);
    }

    private void SaveDocument(XDocument document, string fullPath)
    {
        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = Encoding.UTF8,
            OmitXmlDeclaration = false
        };

        using var writer = XmlWriter.Create(fullPath, settings);
        document.Save(writer);
    }


    private void EnsureDirectoryExists(string path)
    {
        if(!Directory.Exists(path))
        {
            try
            {
                logger.LogInformation("Creating new file directory at {path}", path);
                Directory.CreateDirectory(path);
            }
            catch (UnauthorizedAccessException e)
            {
                logger.LogError("Cannot create directory at {path}", path);
                throw new UnauthorizedAccessException(e.Message);
            }

        }
    }

    private RegistratieVerzoek BuildRegistratieVerzoekModel(OnderhoudsopdrachtAfgerond eventArgs)
    {
        Guid registratieVerzoekId = Guid.NewGuid();
        var filePath = BuildFilePath(eventArgs.Keuringsdatum, eventArgs.Kenteken, eventArgs.CorrelationId);
        var auto = registratieRepository.GetAuto(eventArgs);
        
        return new RegistratieVerzoek()
        {
            Id = registratieVerzoekId,
            Auto = auto,
            RegistratieDatum = eventArgs.Keuringsdatum.ToUniversalTime(),
            FilePath = filePath,
        };
    }

    private RegistratieReactie BuildRegistratieReactieModel(OnderhoudsopdrachtAfgerond eventArgs, Guid registrationId, bool resultaat)
    {
        Guid registratieReactieId = Guid.NewGuid();
            
        var filePath = BuildFilePath(eventArgs.Keuringsdatum, eventArgs.Kenteken, eventArgs.CorrelationId);
        var registratie = registratieRepository.GetVerzoek(registrationId);
        var auto = registratieRepository.GetAuto(eventArgs);

        return new RegistratieReactie()
        {
            Id = registratieReactieId,
            Auto = auto,
            RegistratieVerzoek = registratie,
            Resultaat = resultaat,
            ReactieDatum = eventArgs.Keuringsdatum.ToUniversalTime(),
            FilePath = filePath
        };
    }

    private string BuildFilePath(DateTime keuringsDatum, string kenteken, Guid registratieVerzoekId)
    {
        string date = keuringsDatum.ToString("dd-MM-yyyy");
        return $"{date}-{kenteken}-{registratieVerzoekId}.xml";
    }
}