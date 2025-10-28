using System.Text.Json;
using Xprtz.TvSeries.Application.DTOs;
using Xprtz.TvSeries.Application.Interfaces;

namespace Xprtz.TvSeries.Infrastructure.Clients;

public class TvMazeService : ITvMazeService
{
    private readonly HttpClient _httpClient;

    public TvMazeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://api.tvmaze.com/");
    }

    public async Task<IEnumerable<TvMazeShowDto>> GetShowsByPageAsync(int page)
    {
        var response = await _httpClient.GetAsync($"shows?page={page}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return new List<TvMazeShowDto>();
        }

        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        {
            throw new HttpRequestException("Rate limit exceeded (429). Please slow down requests.");
        }

        response.EnsureSuccessStatusCode();

        var jsonContent = await response.Content.ReadAsStringAsync();
        var shows = JsonSerializer.Deserialize<List<TvMazeShowDto>>(jsonContent);

        return shows ?? new List<TvMazeShowDto>();
    }
}
