using Microsoft.AspNetCore.Mvc;
using Xprtz.TvSeries.Application.DTOs;
using Xprtz.TvSeries.Application.Interfaces;
using Xprtz.TvSeries.Domain.Entities;

namespace Xprtz.TvSeries.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShowsController : ControllerBase
{
    private readonly IShowRepository _showRepository;

    public ShowsController(IShowRepository showRepository)
    {
        _showRepository = showRepository;
    }

    //hier pagination toegevoegd omdat er 11000+ shows zijn in de database :D Anders loopt die vast
    [HttpGet]
    public async Task<IActionResult> GetAllShows([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 100;
        if (pageSize > 1000) pageSize = 1000; // Max limit

        var allShows = await _showRepository.GetAllShowsAsync();
        var totalCount = allShows.Count();
        var shows = allShows
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var response = new
        {
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            Data = shows
        };

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetShowById(Guid id)
    {
        var show = await _showRepository.GetShowByIdAsync(id);
        if (show == null)
        {
            return NotFound();
        }
        return Ok(show);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchShows([FromQuery] string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("Naam vereist.");
        }

        var shows = await _showRepository.SearchShowsByNameAsync(name);
        return Ok(shows);
    }

    [HttpPost]
    public async Task<IActionResult> CreateShow([FromBody] CreateShowDto createDto)
    {
        var show = new Show
        {
            Id = Guid.NewGuid(),
            TvMazeId = null,
            Name = createDto.Name,
            Language = createDto.Language,
            Premiered = createDto.Premiered,
            Genres = createDto.Genres,
            Summary = createDto.Summary
        };

        await _showRepository.AddShowAsync(show);
        await _showRepository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetShowById), new { id = show.Id }, show);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateShow(Guid id, [FromBody] UpdateShowDto updateDto)
    {
        var show = await _showRepository.GetShowByIdAsync(id);
        if (show == null)
        {
            return NotFound();
        }

        show.Name = updateDto.Name;
        show.Language = updateDto.Language;
        show.Premiered = updateDto.Premiered;
        show.Genres = updateDto.Genres;
        show.Summary = updateDto.Summary;

        await _showRepository.UpdateShowAsync(show);
        await _showRepository.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteShow(Guid id)
    {
        var show = await _showRepository.GetShowByIdAsync(id);
        if (show == null)
        {
            return NotFound();
        }

        await _showRepository.DeleteShowAsync(id);
        await _showRepository.SaveChangesAsync();

        return NoContent();
    }
}
