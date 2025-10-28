namespace Xprtz.TvSeries.Application.DTOs;

public record TvMazeShowDto
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public string language { get; set; } = string.Empty;
    public string premiered { get; set; } = string.Empty;
    public List<string> genres { get; set; } = new List<string>();
    public string summary { get; set; } = string.Empty;
}
