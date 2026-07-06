// Api/Dtos/PandaScoreOpponentDto.cs
namespace zad36.Api.Dtos;

using System.Text.Json.Serialization;

public sealed class OpponentDto
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("opponent")]
    public TeamDto? Opponent { get; set; }
}