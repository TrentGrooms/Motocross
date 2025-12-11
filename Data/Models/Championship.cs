namespace MotocrossHistory.Data.Models;

public class Championship
{
    public int Id { get; set; }
    public int SeasonYear { get; set; }
    public string Class { get; set; } = null!;
    public string Champion { get; set; } = null!;
    public string Notes { get; set; } = null!;
}