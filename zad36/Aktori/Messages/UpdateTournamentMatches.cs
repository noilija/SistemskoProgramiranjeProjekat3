namespace zad36.Actors.Messages;

using zad36.Extracted;

public sealed class UpdateTournamentMatches
{
    public int TournamentId { get; set; }
    public List<MatchResult> Matches { get; set; } = new();
}