using GarageJolusv.OnderhoudService.Models;
using GarageJolusv.OnderhoudService.Publishers;
using GarageJolusv.OnderhoudService.Repositories;

namespace GarageJolusv.OnderhoudService.Services;

public class OnderhoudsopdrachtService : IOnderhoudsopdrachtService
{
    private readonly IOnderhoudsopdrachtRepository _repository;
    private readonly IOnderhoudsopdrachtPublisher _publisher;
    private readonly ILogger<OnderhoudsopdrachtService> _logger;

    public OnderhoudsopdrachtService(IOnderhoudsopdrachtRepository repository, IOnderhoudsopdrachtPublisher publisher, ILogger<OnderhoudsopdrachtService> logger)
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

    public async Task OnderhoudsOpdrachtAfronden(Guid autoId)
    {
        ArgumentNullException.ThrowIfNull(autoId);

        var onderhoudsopdracht = _repository.GetByAutoId(autoId);

        if (onderhoudsopdracht != null)
        {
            await _publisher.PublishOnderhoudsopdrachtAfgerond(onderhoudsopdracht);
            _logger.LogInformation("Onderhoudsopdracht afgerond for AutoId: {AutoId}", autoId);
        }

    }
}
