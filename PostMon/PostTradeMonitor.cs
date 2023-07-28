using PostMon.Interfaces;

namespace PostMon
{
    public class PostTradeMonitor
    {
        private readonly IProcessor processor;

        public PostTradeMonitor(IProcessor processor)
        {
            this.processor = processor;
        }

        public bool Start()            
        {           
           processor.Start();

           return true;
        }

        public void Stop()
        {            
           processor.Shutdown();
        }

        public bool IsProcessingCompleted => processor.IsComplete;
    }
}