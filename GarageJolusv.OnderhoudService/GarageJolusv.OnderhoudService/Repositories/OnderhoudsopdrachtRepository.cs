using GarageJolusv.OnderhoudService.Models;

namespace GarageJolusv.OnderhoudService.Repositories;

public class OnderhoudsopdrachtRepository : IOnderhoudsopdrachtRepository
{
    private readonly OnderhoudDbContext _context;

    public OnderhoudsopdrachtRepository(OnderhoudDbContext context)
    {
        _context = context;
    }

    public void Create(Onderhoudsopdracht onderhoudsopdracht)
    {
        _context.Onderhoudsopdrachten.Add(onderhoudsopdracht);
        _context.SaveChanges();
    }

    public IEnumerable<Onderhoudsopdracht> GetAll()
    {
        return _context.Onderhoudsopdrachten.ToList();
    }

    public Onderhoudsopdracht GetByAutoId(Guid autoId)
    {
        return _context.Onderhoudsopdrachten.FirstOrDefault(o => o.AutoId == autoId);
    }
}
