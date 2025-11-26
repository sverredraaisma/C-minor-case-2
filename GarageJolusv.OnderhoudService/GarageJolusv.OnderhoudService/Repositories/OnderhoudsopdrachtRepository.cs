using GarageJolusv.OnderhoudService.Models;
using Microsoft.EntityFrameworkCore;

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

    public Onderhoudsopdracht? GetByAutoId(Guid autoId)
    {
        return _context.Onderhoudsopdrachten.FirstOrDefault(o => o.AutoId == autoId);
    }

    public async Task UpdateStatusAsync(Guid autoId, OnderhoudsopdrachtStatus nieuweStatus)
    {
        var onderhoudsopdracht = await _context.Onderhoudsopdrachten
            .FirstOrDefaultAsync(x => x.AutoId == autoId)
            ?? throw new KeyNotFoundException("Onderhoudsopdracht not found for AutoId: " + autoId);

        onderhoudsopdracht.Status = nieuweStatus;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Status kon niet worden bijgewerkt omdat iemand anders het al heeft veranderd.");
        }
    }

    public async Task UpdateAsync(Onderhoudsopdracht onderhoudsopdracht)
    {
        var existing = await _context.Onderhoudsopdrachten.FindAsync(onderhoudsopdracht.Id);
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(onderhoudsopdracht);
        }
        else
        {
            throw new KeyNotFoundException("Onderhoudsopdracht not found with Id: " + onderhoudsopdracht.Id);
        }

        await _context.SaveChangesAsync();
    }
}
