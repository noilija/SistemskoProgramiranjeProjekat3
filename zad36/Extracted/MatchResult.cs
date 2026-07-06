
namespace zad36.Extracted;

public sealed record MatchResult(
    int MatchId,
    int? TournamentId,
    string TournamentName,
    int? TeamAId,
    string TeamAName,
    int? TeamAScore,
    int? TeamBId,
    string TeamBName,
    int? TeamBScore,
    int? WinnerTeamId,
    string WinnerTeamName,
    string Status,
    DateTimeOffset? BeginAt
);