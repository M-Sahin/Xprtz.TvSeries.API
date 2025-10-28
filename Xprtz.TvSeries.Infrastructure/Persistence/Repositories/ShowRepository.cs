using Microsoft.EntityFrameworkCore;
using Xprtz.TvSeries.Application.Interfaces;
using Xprtz.TvSeries.Domain.Entities;

namespace Xprtz.TvSeries.Infrastructure.Persistence.Repositories;

public class ShowRepository : IShowRepository
{
    private readonly ApplicationDbContext _context;

    public ShowRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Show?> GetShowByIdAsync(Guid id)
    {
        return await _context.Shows.FindAsync(id);
    }

    public async Task<IEnumerable<Show>> GetAllShowsAsync()
    {
        return await _context.Shows.ToListAsync();
    }

    public async Task<IEnumerable<Show>> SearchShowsByNameAsync(string nameQuery)
    {
        return await _context.Shows
            .Where(s => s.Name.ToLower().Contains(nameQuery.ToLower()))
            .ToListAsync();
    }

    public async Task AddShowAsync(Show show)
    {
        await _context.Shows.AddAsync(show);
    }

    public Task UpdateShowAsync(Show show)
    {
        _context.Shows.Update(show);
        return Task.CompletedTask;
    }

    public async Task DeleteShowAsync(Guid id)
    {
        var show = await _context.Shows.FindAsync(id);
        if (show != null)
        {
            _context.Shows.Remove(show);
        }
    }

    public async Task<bool> DoesTvMazeShowExistAsync(int tvMazeId)
    {
        return await _context.Shows.AnyAsync(s => s.TvMazeId == tvMazeId);
    }

    public async Task AddRangeAsync(IEnumerable<Show> shows)
    {
        await _context.Shows.AddRangeAsync(shows);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
