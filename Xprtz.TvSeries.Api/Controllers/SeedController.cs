using Microsoft.AspNetCore.Mvc;
using Xprtz.TvSeries.Infrastructure.Services;

namespace Xprtz.TvSeries.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly TvMazeDataSeeder _seeder;
    private readonly ILogger<SeedController> _logger;

    public SeedController(TvMazeDataSeeder seeder, ILogger<SeedController> logger)
    {
        _seeder = seeder;
        _logger = logger;
    }

    /// <summary>
    /// Start het seeden van TV shows vanuit de TvMaze API
    /// </summary>
    [HttpPost("start")]
    public IActionResult StartSeeding()
    {
        if (_seeder.IsSeeding)
        {
            return BadRequest(new { message = "Seeding is al bezig." });
        }

        _logger.LogInformation("Seeding handmatig gestart via API.");

        // Start seeding in de achtergrond
        _ = Task.Run(async () =>
        {
            try
            {
                await _seeder.StartSeedingAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fout tijdens seeding.");
            }
        });

        return Accepted(new { message = "Seeding gestart. Dit kan even duren." });
    }

    /// <summary>
    /// Controleer de status van de seeder
    /// </summary>
    [HttpGet("status")]
    public IActionResult GetSeedingStatus()
    {
        return Ok(new
        {
            isSeeding = _seeder.IsSeeding,
            message = _seeder.IsSeeding ? "Seeding is bezig..." : "Seeding is niet actief."
        });
    }
}
