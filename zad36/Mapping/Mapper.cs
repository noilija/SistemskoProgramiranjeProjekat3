// Mapping/PandaScoreMapper.cs
namespace zad36.Mapping;

using zad36.Api.Dtos;
using zad36.Extracted;

public static class Mapper
{
    public static MatchResult ToMatchResult(MatchDto match)
    {
        var teamA = match.Opponents.ElementAtOrDefault(0)?.Opponent;
        var teamB = match.Opponents.ElementAtOrDefault(1)?.Opponent;

        var teamAScore = match.Results
            .FirstOrDefault(r => r.TeamId == teamA?.Id)
            ?.Score;

        var teamBScore = match.Results
            .FirstOrDefault(r => r.TeamId == teamB?.Id)
            ?.Score;

        var winnerName =
            match.WinnerId == teamA?.Id ? teamA?.Name :
            match.WinnerId == teamB?.Id ? teamB?.Name :
            "Unknown";

        return new MatchResult(
            match.Id,
            match.Tournament?.Id,
            match.Tournament?.Name ?? "Unknown tournament",
            teamA?.Id,
            teamA?.Name ?? "Unknown team",
            teamAScore,
            teamB?.Id,
            teamB?.Name ?? "Unknown team",
            teamBScore,
            match.WinnerId,
            winnerName ?? "Unknown",
            match.Status ?? "unknown",
            match.BeginAt
        );
    }
}