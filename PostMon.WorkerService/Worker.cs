namespace PostMon.WorkerService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> logger;
        private readonly PostTradeMonitor monitor;

        public Worker(PostTradeMonitor monitor, ILogger<Worker> logger)
        {            
            this.monitor = monitor;
            this.logger = logger;
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            Task.Run(monitor.Start);
            return base.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker stopped at : {time}", DateTimeOffset.Now);
            return Task.Run(monitor.Stop);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {                     
            while (!stoppingToken.IsCancellationRequested || !monitor.IsProcessingCompleted)
            {
                //Task.Run(() => monitor.Run());
                //logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                //await Task.Delay(1000, stoppingToken);
            }            
        }
    }
}