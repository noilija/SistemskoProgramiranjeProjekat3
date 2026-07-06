namespace zad36.Konfiguracija
{
    public sealed class PandaScoreOptions
    {
        public string BaseUrl { get; init; } ="https://api.pandascore.co";
        public string Token { get; init; } ="";
        public int DefaultPerPage { get; init; } = 5;

        public int TournamentId { get; set; }
        public int PollingIntervalSeconds { get; set; } = 60;
    }
}