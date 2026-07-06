using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using zad36.Actors;
using zad36.Api;
using zad36.Konfiguracija;
using zad36.Web;
using zad36.Rx;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile(
    "appsettings.Local.json",
    optional: true,
    reloadOnChange: true);

builder.Services.Configure<PandaScoreOptions>(
    builder.Configuration.GetSection("PandaScore"));

builder.Services.AddHttpClient<PandaScoreClientApi>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<PandaScoreOptions>>().Value;

    client.BaseAddress = new Uri(options.BaseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", options.Token);
});

builder.Services.AddSingleton<ActorSystemHolder>();
builder.Services.AddHostedService<RxMatchService>();

var app = builder.Build();

app.MapPandaScoreDebugEndpoints();

app.Run();