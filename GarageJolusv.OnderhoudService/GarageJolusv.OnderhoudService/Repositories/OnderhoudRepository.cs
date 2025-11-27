using GarageJolusv.CommunicationModels.OnderhoudService.Commands;
using GarageJolusv.OnderhoudService.EFMappings;
using GarageJolusv.OnderhoudService.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageJolusv.OnderhoudService.Repositories;

public class OnderhoudRepository : IOnderhoudRepository
{
    private readonly OnderhoudDbContext _context;

    public OnderhoudRepository(OnderhoudDbContext context)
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
        return _context
            .Onderhoudsopdrachten.Where(o => o.Status != OnderhoudsopdrachtStatus.Afgerond)
            .OrderBy(o => o.InsertedAt).ToList();
    }

    public IEnumerable<Onderhoudsopdracht> GetAllAfgerondOnderhoudsopdrachten()
    {
        return _context
            .Onderhoudsopdrachten       
            .Include(o => o.Werkzaamheden)
            .Include(o => o.UurtariefWerkzaamheden)
            .ThenInclude(u => u.Werkzaamheid)
            .Where(o => o.Status == OnderhoudsopdrachtStatus.Afgerond)
            .OrderBy(o => o.InsertedAt).ToList();
    }

    public Onderhoudsopdracht? GetByAutoId(Guid autoId)
    {
        return _context.Onderhoudsopdrachten
            .Include(o => o.Werkzaamheden)
            .Include(o => o.UurtariefWerkzaamheden)
            .ThenInclude(u => u.Werkzaamheid)
            .FirstOrDefault(o => o.AutoId == autoId);
    }

    public IEnumerable<Werkzaamheid> GetAllWerkzaamheden()
    {
        return _context.Werkzaamheden.OrderBy(r => r.Naam).ToList();
    }

    public void AddWerkzaamheidToOnderhoudsOpdracht(Guid autoId, Guid werkzaamheidId)
    {
        var werkzaamheid = _context.Werkzaamheden.FirstOrDefault(w => w.Id == werkzaamheidId);

        if (werkzaamheid == null)
        {
            throw new Exception("Werkzaamheid not found");
        }
        
        var onderhoudsopdracht = GetByAutoId(autoId);
        
        onderhoudsopdracht.Werkzaamheden.Add(werkzaamheid);
        _context.SaveChanges();
    }

    public void AddUurtariefWerkzaamheidToOnderhoudsOpdracht(AddUurtariefWerkzaamheidToOnderhoudsopdracht command)
    {
        var werkzaamheid = _context.Werkzaamheden
            .FirstOrDefault(w => w.Id == command.WerkzaamheidId);
        
        if (werkzaamheid == null)
        {
            throw new Exception("Werkzaamheid not found");
        }
        
        var uurtariefWerkzaamheid = new UurtariefWerkzaamheid
        {
            Beschrijving = command.Beschrijving,
            Uren = command.Uren,
            Minuten = command.Minuten,
            Werkzaamheid = werkzaamheid
        };
        
        var onderhoudsopdracht = GetByAutoId(command.AutoId);
        onderhoudsopdracht.UurtariefWerkzaamheden.Add(uurtariefWerkzaamheid);
        
        _context.SaveChanges();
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
