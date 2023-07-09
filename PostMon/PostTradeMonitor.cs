using PostMon.Interfaces;
using PostMon.Processors;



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
    }
}