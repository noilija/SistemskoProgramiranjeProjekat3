namespace zad36.Extracted;

public sealed class TeamStats
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = "";
    public int Wins { get; set; }
    public int Losses { get; set; }
    public double WinRate { get; set; }
}