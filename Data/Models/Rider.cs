namespace MotocrossHistory.Data.Models;

public class Rider
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Nationality { get; set; } = null!;
    public int BirthYear { get; set; }
    public int Wins250 { get; set; }
    public int Wins450 { get; set; }
    public int ChampionshipsCount { get; set; }
    public string Bio { get; set; } = null!;
}
