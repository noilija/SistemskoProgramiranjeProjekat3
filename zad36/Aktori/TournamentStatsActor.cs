namespace zad36.Actors;

using Akka.Actor;
using zad36.Actors.Messages;
using zad36.Extracted;
using zad36.Services;


public class TournamentStatsActor :ReceiveActor
{
    private int tournamentId;
    private List<MatchResult> matches = new();

    public TournamentStatsActor()
    {
        Receive<UpdateTournamentMatches>(message =>
        {
            tournamentId = message.TournamentId;
            matches = message.Matches;
        });


        Receive<GetTournamentStats>(message =>
        {
            var stats = TeamStatsCalculator.Calculate(matches);

            var response = new TournamentStatsResponse();

            response.TournamentId = tournamentId;
            response.Matches = matches;
            response.Stats = stats;

            Sender.Tell(response);
        });
    }
}