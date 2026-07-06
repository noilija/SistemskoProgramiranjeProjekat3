namespace zad36.Rx;

using System.Reactive.Concurrency;
using System.Reactive.Linq;
using Akka.Actor;
using Microsoft.Extensions.Options;
using zad36.Actors;
using zad36.Actors.Messages;
using zad36.Api;
using zad36.Extracted;
using zad36.Konfiguracija;
using zad36.Mapping;

public class RxMatchService : BackgroundService
{
    private readonly PandaScoreClientApi client;
    private readonly ActorSystemHolder aktori;
    private readonly PandaScoreOptions options;
    
    public RxMatchService(
        PandaScoreClientApi client,
        ActorSystemHolder aktori,
        IOptions<PandaScoreOptions> options)
    {
        this.client = client;
       this.aktori = aktori;
        this.options = options.Value;
    }


    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(options.PollingIntervalSeconds);

        var stream = Observable
        .Interval(interval, TaskPoolScheduler.Default)
        .StartWith(0);

         var subscription = stream.Subscribe(async _ =>
        {
            try
            {
                await FetchAndSendToActor(stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska tokom Rx prikupljanja meceva." + ex.Message);
            }
        });
    
            stoppingToken.Register(() =>
            {
                subscription.Dispose();
            });

            return Task.CompletedTask;
    }


        private async Task FetchAndSendToActor(CancellationToken cancellationToken)
        {
            Console.WriteLine($"Rx preuzima meceve za turnir {options.TournamentId}.");

            // iz api treba da uzmem
            var matches = await client.GetTournamentMatchesParsedAsync(
                options.TournamentId,
                cancellationToken);

            var matchResults = new List<MatchResult>();

            // kad stigne api onda se mapira
            foreach (var match in matches)
            {
                var matchResult = Mapper.ToMatchResult(match);
                matchResults.Add(matchResult);
            }


            var message = new UpdateTournamentMatches();
            message.TournamentId = options.TournamentId;
            message.Matches = matchResults;

            aktori.TournamentStatsActor.Tell(message);

            Console.WriteLine($"Rx je poslao {matchResults.Count} meceva aktoru.");
        }
    }
