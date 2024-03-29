using Disruptor;
using PostMon.Models;

namespace PostMon.EventHandlers
{
    public class PostTradeEventHandler : TradeRecordEventHandler, IEventHandler<Trade>
    {
        public void OnEvent(Trade trade, long sequence, bool endOfBatch)
        {
            OnEvent(trade.getTradeRecord());
        }
    }  

    public class TradeRecordEventHandler 
    {
        private readonly Dictionary<string, TradeSummaryRecord> tradeSummaryCache = new Dictionary<string, TradeSummaryRecord>();
        
        public Dictionary<string, TradeSummaryRecord> TradeSummary { get => tradeSummaryCache; }

        public void OnEvent(TradeRecord trade)
        {
            if (tradeSummaryCache.TryGetValue(trade.symbol, out TradeSummaryRecord tradeSummary))
                tradeSummary.UpdateTradeSummary(trade);
            else
                tradeSummaryCache.Add(trade.symbol, new TradeSummaryRecord(trade));
        }

        public void Reset() { tradeSummaryCache?.Clear(); }
    }
}