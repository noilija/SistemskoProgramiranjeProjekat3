// Api/Dtos/PandaScoreTeamDto.cs
namespace zad36.Api.Dtos;

using System.Text.Json.Serialization;

public sealed class TeamDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("acronym")]
    public string? Acronym { get; set; }
}