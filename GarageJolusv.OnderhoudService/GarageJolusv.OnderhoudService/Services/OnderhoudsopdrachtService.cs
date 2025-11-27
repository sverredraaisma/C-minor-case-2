using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.CommunicationModels.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Publishers;
using GarageJolusv.OnderhoudService.Repositories;

namespace GarageJolusv.OnderhoudService.Services;

public class OnderhoudsopdrachtService : IOnderhoudsopdrachtService
{
    private readonly IOnderhoudRepository _repository;
    private readonly IOnderhoudsopdrachtPublisher _publisher;
    private readonly ILogger<OnderhoudsopdrachtService> _logger;

    public OnderhoudsopdrachtService(IOnderhoudRepository repository, IOnderhoudsopdrachtPublisher publisher, ILogger<OnderhoudsopdrachtService> logger)
    {
        _repository = repository;
        _publisher = publisher;
        _logger = logger;
    }

    public void CreateOnderhoudsopdracht(Onderhoudsopdracht onderhoudsopdracht)
    {
        ArgumentNullException.ThrowIfNull(onderhoudsopdracht);

        _repository.Create(onderhoudsopdracht);
        _logger.LogInformation("Onderhoudsopdracht created for AutoId: {AutoId}", onderhoudsopdracht.AutoId);
    }

    public IEnumerable<Onderhoudsopdracht> GetAllOnderhoudsopdrachten()
    {
        return _repository.GetAll();
    }
    
    public IEnumerable<Onderhoudsopdracht> GetAllAfgerondeOnderhoudsopdrachten()
    {
        return _repository.GetAllAfgerondOnderhoudsopdrachten();
    }
    
    public Onderhoudsopdracht GetById(Guid id)
    {
        return _repository.GetByAutoId(id);
    }

    public async Task<Response> OnderhoudsOpdrachtAfronden(Guid autoId)
    {
        var onderhoudsopdracht = _repository.GetByAutoId(autoId) 
            ?? throw new KeyNotFoundException($"Onderhoudsopdracht with AutoId {autoId} not found.");

        await _repository.UpdateStatusAsync(autoId, OnderhoudsopdrachtStatus.Afgerond);

        await _publisher.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht);
        _logger.LogInformation("Onderhoudsopdracht afgerond for AutoId: {AutoId}", autoId);

        return new Response
        {
            Message = "Onderhoudsopdracht succesvol afgerond",
            Success = true
        };
    }

    public async Task<Response> OnderhoudsOpdrachtStarten(Guid autoId, OnderhoudsopdrachtStarten opdrachtStarten)
    {
        ArgumentNullException.ThrowIfNull(opdrachtStarten);

        var onderhoudsopdracht = _repository.GetByAutoId(autoId)
            ?? throw new KeyNotFoundException($"Onderhoudsopdracht with AutoId {autoId} not found.");

        onderhoudsopdracht.Status = OnderhoudsopdrachtStatus.InUitvoering;

        await _repository.UpdateAsync(onderhoudsopdracht);
        await _publisher.PublishOnderhoudsopdrachtGestart(autoId);

        return new Response
        {
            Message = "Onderhoudsopdracht gestart voor: " + onderhoudsopdracht.Kenteken,
            Success = true
        };
    }

    public async Task<Response> StartGegevensToevoegen(Guid autoId, OnderhoudsopdrachtStarten opdrachtStarten)
    {
        ArgumentNullException.ThrowIfNull(opdrachtStarten);

        var onderhoudsopdracht = _repository.GetByAutoId(autoId)
                                 ?? throw new KeyNotFoundException($"Onderhoudsopdracht with AutoId {autoId} not found.");

        onderhoudsopdracht.MonteurKilometerstand = opdrachtStarten.MonteurKilometerstand;
        _logger.LogInformation("Adding kilometers");
        await _repository.UpdateAsync(onderhoudsopdracht);
        await _publisher.PublishOnderhoudsopdrachtGestart(autoId);

        return new Response
        {
            Message = "Startgegevens toegevoegd voor: " + onderhoudsopdracht.Kenteken,
            Success = true
        };
    }

    public void AddWerkzaamheidToOnderhoudsOpdracht(Guid autoId, Guid werkzaamheidId)
    {
        _repository.AddWerkzaamheidToOnderhoudsOpdracht(autoId, werkzaamheidId);
    }
    
    public void AddUurtariefWerkzaamheidToOnderhoudsOpdracht(AddUurtariefWerkzaamheidToOnderhoudsopdracht werkzaamheid)
    {
        _repository.AddUurtariefWerkzaamheidToOnderhoudsOpdracht(werkzaamheid);
    }
}
