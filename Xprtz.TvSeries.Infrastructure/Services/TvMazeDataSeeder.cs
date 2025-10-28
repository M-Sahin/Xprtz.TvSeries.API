using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xprtz.TvSeries.Application.Interfaces;
using Xprtz.TvSeries.Domain.Entities;

namespace Xprtz.TvSeries.Infrastructure.Services;

public class TvMazeDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TvMazeDataSeeder> _logger;
    private bool _isSeeding = false;

    public TvMazeDataSeeder(IServiceProvider serviceProvider, ILogger<TvMazeDataSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public bool IsSeeding => _isSeeding;

    public async Task<string> StartSeedingAsync(CancellationToken cancellationToken = default)
    {
        if (_isSeeding)
        {
            return "Seeding is al bezig.";
        }

        _isSeeding = true;
        
        try
        {
            _logger.LogInformation("TvMaze Data Seeder gestart.");

            using var scope = _serviceProvider.CreateScope();
            var tvMazeService = scope.ServiceProvider.GetRequiredService<ITvMazeService>();
            var showRepository = scope.ServiceProvider.GetRequiredService<IShowRepository>();

            int page = 0;
            int totalAdded = 0;

            while (true)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogInformation("Seeder gestopt.");
                    break;
                }

                try
                {
                    _logger.LogInformation("Ophalen pagina {Page}...", page);

                    var shows = await tvMazeService.GetShowsByPageAsync(page);

                    if (shows == null || !shows.Any())
                    {
                        _logger.LogInformation("Seeding gestopt, geen nieuwe pagina's gevonden.");
                        break;
                    }

                    var filteredShows = shows.Where(s =>
                        DateTime.TryParse(s.premiered, out var premieredDate) && premieredDate.Year > 2014);

                    var newShows = new List<Show>();

                    foreach (var showDto in filteredShows)
                    {
                        if (!await showRepository.DoesTvMazeShowExistAsync(showDto.id))
                        {
                            var show = new Show
                            {
                                Id = Guid.NewGuid(),
                                TvMazeId = showDto.id,
                                Name = showDto.name ?? string.Empty,
                                Language = showDto.language ?? string.Empty,
                                Premiered = DateTime.TryParse(showDto.premiered, out var premieredDate) ? premieredDate : null,
                                Genres = showDto.genres ?? new List<string>(),
                                Summary = showDto.summary ?? string.Empty
                            };

                            newShows.Add(show);
                        }
                    }

                    if (newShows.Any())
                    {
                        await showRepository.AddRangeAsync(newShows);
                        await showRepository.SaveChangesAsync();
                        totalAdded += newShows.Count;
                        _logger.LogInformation("Toegevoegd {Count} nieuwe shows van pagina {Page}.", newShows.Count, page);
                    }
                    else
                    {
                        _logger.LogInformation("Geen nieuwe shows om toe te voegen van pagina {Page}.", page);
                    }

                    page++;

                    // Rate limiter
                    await Task.Delay(500, cancellationToken);
                }
                catch (HttpRequestException ex) when (ex.Message.Contains("429"))
                {
                    _logger.LogWarning("Rate limit hit. Wachten 5 seconden voordat we het opnieuw proberen...");
                    await Task.Delay(5000, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Er is een fout opgetreden tijdens het seeden van gegevens.");
                    break;
                }
            }

            _logger.LogInformation("TvMaze Data Seeder voltooid. Totaal toegevoegd: {TotalAdded} shows.", totalAdded);
            return $"Seeding voltooid. Totaal toegevoegd: {totalAdded} shows.";
        }
        finally
        {
            _isSeeding = false;
        }
    }
}
