using PostMon.WorkerService;
using PostMon.Infrastructure;
using Amazon.S3;
using System.Reflection;

Console.WriteLine("app path = " + Directory.GetCurrentDirectory());

IConfigurationRoot configRoot = new ConfigurationBuilder()
    
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddYamlFile("postmonservice.yaml", optional: false, reloadOnChange: true)
                        .AddUserSecrets(Assembly.GetExecutingAssembly(), true)
                        .Build();


IHost host = Host.CreateDefaultBuilder(args)
    .UseSystemd()
    .UseWindowsService()
    .ConfigureServices(services =>
    {        
        services.AddHostedService<Worker>();
        services.AddOptions();
        services.AddLogging();        
        services.AddDefaultAWSOptions(configRoot.GetAWSOptions());
        services.AddAWSService<IAmazonS3>();
        services.InjectCoreServices(configRoot);
    })
    .Build();

await host.RunAsync();