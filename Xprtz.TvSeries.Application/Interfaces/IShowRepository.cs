using Xprtz.TvSeries.Domain.Entities;

namespace Xprtz.TvSeries.Application.Interfaces;

public interface IShowRepository
{
    Task<Show?> GetShowByIdAsync(Guid id);
    Task<IEnumerable<Show>> GetAllShowsAsync();
    Task<IEnumerable<Show>> SearchShowsByNameAsync(string nameQuery);
    Task AddShowAsync(Show show);
    Task UpdateShowAsync(Show show);
    Task DeleteShowAsync(Guid id);
    Task<bool> DoesTvMazeShowExistAsync(int tvMazeId);
    Task AddRangeAsync(IEnumerable<Show> shows);
    Task<int> SaveChangesAsync();
}
