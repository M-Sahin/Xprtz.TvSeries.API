using Xprtz.TvSeries.Application.DTOs;

namespace Xprtz.TvSeries.Application.Interfaces;

public interface ITvMazeService
{
    Task<IEnumerable<TvMazeShowDto>> GetShowsByPageAsync(int page);
}
