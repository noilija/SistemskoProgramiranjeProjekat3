namespace zad36.Actors.Messages;

using zad36.Extracted;

public sealed class TournamentStatsResponse
{
    public int TournamentId { get; set; }
    public List<MatchResult> Matches { get; set; } = new();
    public List<TeamStats> Stats { get; set; } = new();
}