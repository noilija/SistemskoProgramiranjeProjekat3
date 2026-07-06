// Api/Dtos/PandaScoreTournamentDto.cs
namespace zad36.Api.Dtos;

using System.Text.Json.Serialization;

public sealed class TournamentDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}