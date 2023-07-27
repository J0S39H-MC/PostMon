using PostMon.WorkerService;
using PostMon.Infrastructure;
using Microsoft.Extensions.Configuration;



IConfigurationRoot configRoot = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                        .AddYamlFile("postmonservice.yaml")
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