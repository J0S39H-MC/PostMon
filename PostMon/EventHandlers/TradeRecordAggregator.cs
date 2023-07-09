using PostMon.Models;

namespace PostMon.EventHandlers
{
    internal class TradeRecordAggregator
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
    }
}
