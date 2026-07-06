using zad36.Api.Dtos;

namespace zad36.Api
{

    public class PandaScoreClientApi
    {
       private readonly HttpClient httpClient;


     public PandaScoreClientApi(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public Task<string> GetVideoGamesAsync(CancellationToken cancellationToken)
    {
        return GetRawAsync("/videogames", cancellationToken);
    }


    public Task<string> GetPastMatchesAsync(int perPage, CancellationToken cancellationToken)
    {
        return GetRawAsync($"/matches/past?per_page={perPage}", cancellationToken);
    }

    public Task<string> GetTournamentMatchesAsync(int tournamentId, CancellationToken cancellationToken)
    {
        return GetRawAsync($"/tournaments/{tournamentId}/matches", cancellationToken);
    }

    private async Task<string> GetRawAsync(string path, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(path, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        response.EnsureSuccessStatusCode();

        return body;
    }


    public async Task<List<MatchDto>> GetPastMatchesParsedAsync(
        int perPage,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"/matches/past?per_page={perPage}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var matches = await response.Content.ReadFromJsonAsync<List<MatchDto>>(
            cancellationToken);

        return matches ?? [];
    }

    public async Task<List<MatchDto>> GetTournamentMatchesParsedAsync(
        int tournamentId,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"/tournaments/{tournamentId}/matches",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var matches = await response.Content.ReadFromJsonAsync<List<MatchDto>>(
            cancellationToken);

        return matches ?? [];
    }


    }
}
