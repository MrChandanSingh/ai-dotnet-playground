using AiAssistant.Cli;
using AiAssistant.Cli.Configuration;
using AiAssistant.Cli.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, config) =>
    {
        config.AddJsonFile("appsettings.Development.json", optional: true)
              .AddUserSecrets<Program>(optional: true)
              .AddEnvironmentVariables();
    })
    .ConfigureServices((ctx, services) =>
    {
        var openAiSection = ctx.Configuration.GetSection("OpenAi");
        services.Configure<AppSettings>(openAiSection);

        services.AddSingleton<App>(); // your main app
        services.AddSingleton<ChatClient>();
        services.AddSingleton<App>();

    })
    .Build();

var app = host.Services.GetRequiredService<App>();
await app.RunAsync();
