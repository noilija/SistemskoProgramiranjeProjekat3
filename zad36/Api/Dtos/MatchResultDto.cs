
namespace zad36.Api.Dtos;

using System.Text.Json.Serialization;

public sealed class MatchResultDto
{
    [JsonPropertyName("team_id")]
    public int? TeamId { get; set; }

    [JsonPropertyName("score")]
    public int? Score { get; set; }
}