using Disruptor;
using PostMon.Models;

namespace PostMon.EventHandlers
{
    public class PostTradeEventHandler : IEventHandler<Trade>
    {
        private readonly Dictionary<string, TradeSummaryRecord> tradeSummaryCache = new Dictionary<string, TradeSummaryRecord>();

        public Dictionary<string, TradeSummaryRecord> TradeSummary { get => tradeSummaryCache; }

        public void OnEvent(Trade trade, long sequence, bool endOfBatch)
        {
            if (tradeSummaryCache.TryGetValue(trade.Symbol, out TradeSummaryRecord tradeSummary))
                tradeSummary.UpdateTradeSummary(trade);
            else
                tradeSummaryCache.Add(trade.Symbol, new TradeSummaryRecord(trade));
        }

        public void Reset() { tradeSummaryCache?.Clear(); }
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