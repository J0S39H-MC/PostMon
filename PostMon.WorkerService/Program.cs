using PostMon.WorkerService;
using PostMon.Infrastructure;
using Microsoft.Extensions.Configuration;
using Serilog.Core;

Console.WriteLine("app path = " + Directory.GetCurrentDirectory());


IConfigurationRoot configRoot = new ConfigurationBuilder()
    
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddYamlFile("postmonservice.yaml", optional: false, reloadOnChange: true)
                        .Build();


IHost host = Host.CreateDefaultBuilder(args)
    .UseSystemd()
    .UseWindowsService()
    .ConfigureServices(services =>
    {
        services.AddHostedService<Worker>();
        services.AddOptions();
        services.AddLogging();
        services.InjectCoreServices(configRoot);
    })
    .Build();

await host.RunAsync();