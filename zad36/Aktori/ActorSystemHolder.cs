namespace zad36.Actors;
using Akka.Configuration;
using Akka.Actor;

public class ActorSystemHolder
{
    public ActorSystem ActorSystem { get;  }
    public IActorRef TournamentStatsActor { get; }


    public ActorSystemHolder()
    {
        var config = ConfigurationFactory.ParseString(@"
            akka.actor.default-dispatcher {
                type = Dispatcher
                executor= thread-pool-executor
                throughput = 10
            }");
        ActorSystem = ActorSystem.Create("zad36System", config);
        TournamentStatsActor = ActorSystem.ActorOf(Props.Create(() => new TournamentStatsActor()), "TournamentStatsActor");
    }
}