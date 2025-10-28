namespace Xprtz.TvSeries.Application.DTOs;

public class CreateShowDto
{
    public string Name { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public DateTime? Premiered { get; set; }
    public List<string> Genres { get; set; } = new List<string>();
    public string Summary { get; set; } = string.Empty;
}
