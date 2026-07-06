namespace zad36.Web;

using zad36.Api;
using zad36.Mapping;
using zad36.Extracted;
using zad36.Web;
using zad36.Services;
using zad36.Actors;
using zad36.Actors.Messages;
using Akka.Actor;

public static class PandaScoreDebugEndpoints
{
    public static void MapPandaScoreDebugEndpoints(this WebApplication app)
    {
        app.MapGet("/debug/pandascore/videogames", async (
            PandaScoreClientApi client,
            CancellationToken cancellationToken) =>
        {
            var json = await client.GetVideoGamesAsync(cancellationToken);
            return Results.Content(json, "application/json");
        });

        app.MapGet("/debug/pandascore/matches/past", async (
            int? perPage,
            PandaScoreClientApi client,
            CancellationToken cancellationToken) =>
        {
            var json = await client.GetPastMatchesAsync(perPage ?? 5, cancellationToken);
            return Results.Content(json, "application/json");
        });

        app.MapGet("/debug/pandascore/tournaments/{tournamentId:int}/matches", async (
            int tournamentId,
            PandaScoreClientApi client,
            CancellationToken cancellationToken) =>
        {
            var json = await client.GetTournamentMatchesAsync(tournamentId, cancellationToken);
            return Results.Content(json, "application/json");
        });

        app.MapGet("/debug/pandascore/matches/past/parsed", async (
        int? perPage,
        PandaScoreClientApi client,
        CancellationToken cancellationToken) =>
        {
            var matches = await client.GetPastMatchesParsedAsync(perPage ?? 5, cancellationToken);
            var result = matches.Select(Mapper.ToMatchResult);

            return Results.Ok(result);
        });


        app.MapGet("/debug/pandascore/matches/past/stats", async (
        int? perPage,
        PandaScoreClientApi client,
        CancellationToken cancellationToken) =>
        {
            var matches = await client.GetPastMatchesParsedAsync(perPage ?? 10, cancellationToken);
            var extractedMatches = matches.Select(Mapper.ToMatchResult).ToList();
            var stats = TeamStatsCalculator.Calculate(extractedMatches);

            return Results.Ok(stats);
        });

        app.MapGet("/debug/pandascore/tournaments/{tournamentId:int}/stats", async (
        int tournamentId,
        PandaScoreClientApi client,
        CancellationToken cancellationToken) =>
        {
            var matches = await client.GetTournamentMatchesParsedAsync(tournamentId, cancellationToken);

            var matchResults = new List<MatchResult>();

            foreach (var match in matches)
            {
                var matchResult = Mapper.ToMatchResult(match);
                matchResults.Add(matchResult);
            }

            var stats = TeamStatsCalculator.Calculate(matchResults);

            return Results.Ok(stats);
        });


        app.MapGet("/debug/actors/tournaments/{tournamentId:int}/refresh-and-stats", async (
        int tournamentId,
        PandaScoreClientApi client,
        ActorSystemHolder actors,
        CancellationToken cancellationToken) =>
        {
            var matches = await client.GetTournamentMatchesParsedAsync(tournamentId, cancellationToken);

            var matchResults = new List<MatchResult>();

            foreach (var match in matches)
            {
                var matchResult = Mapper.ToMatchResult(match);
                matchResults.Add(matchResult);
            }

            var updateMessage = new UpdateTournamentMatches();
            updateMessage.TournamentId = tournamentId;
            updateMessage.Matches = matchResults;

            actors.TournamentStatsActor.Tell(updateMessage);

            var getStatsMessage = new GetTournamentStats();
            getStatsMessage.TournamentId = tournamentId;

            var response = await actors.TournamentStatsActor.Ask<TournamentStatsResponse>(
                getStatsMessage,
                TimeSpan.FromSeconds(5));

            return Results.Ok(response);
        });


        app.MapGet("/api/tournaments/{tournamentId:int}/stats", async (
        int tournamentId,
        ActorSystemHolder actors) =>
        {
            var message = new GetTournamentStats();
            message.TournamentId = tournamentId;

            var response = await actors.TournamentStatsActor.Ask<TournamentStatsResponse>(
                message,
                TimeSpan.FromSeconds(5));

            return Results.Ok(response);
        });
    }
}
