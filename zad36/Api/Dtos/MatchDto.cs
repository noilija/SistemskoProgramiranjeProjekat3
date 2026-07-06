// Api/Dtos/PandaScoreMatchDto.cs
namespace zad36.Api.Dtos;

using System.Text.Json.Serialization;

public sealed class MatchDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("winner_id")]
    public int? WinnerId { get; set; }

    [JsonPropertyName("begin_at")]
    public DateTimeOffset? BeginAt { get; set; }

    [JsonPropertyName("tournament")]
    public TournamentDto? Tournament { get; set; }

    [JsonPropertyName("opponents")]
    public List<OpponentDto> Opponents { get; set; } = [];

    [JsonPropertyName("results")]
    public List<MatchResultDto> Results { get; set; } = [];
}