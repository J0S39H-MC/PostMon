namespace PostMon.Models
{
    public sealed class TradeSummaryRecord
    {
        private ulong volumePriceTotal;
        private ulong lastTime = 0;

        private TradeSummaryRecord() { }

        public TradeSummaryRecord(Trade trade)
        {
            Symbol = trade.Symbol;
            UpdateTradeSummary(trade);
        }

        public TradeSummaryRecord(TradeRecord tradeRecord) 
        {
            Symbol = tradeRecord.symbol;
            UpdateTradeSummary(tradeRecord);    
        }

        public string Symbol { get; private set; }

        public ulong MaxTimeGap { get; private set; }

        public ulong TotalVolume { get; private set; }

        public ulong MaxPrice { get; private set; }

        public ulong WeightedAveragePrice { get; private set; }

        public void UpdateTradeSummary(Trade trade)
        {
            if (trade == null)
                return;

            UpdateMaxTime(trade.TimeStamp);

            UpdateTotalVolume(trade.Quantity);

            UpdateWAP(trade.Quantity, trade.Price);

            UpdateMaxPrice(trade.Price);
        }

        public void UpdateTradeSummary(TradeRecord trade)
        {
            if (trade == null)
                return;

            UpdateMaxTime(trade.timeStamp);

            UpdateTotalVolume(trade.quantity);
            
            UpdateWAP(trade.quantity, trade.price);
            
            UpdateMaxPrice(trade.price);
        }

        private void UpdateMaxPrice(Trade trade)
        {
            if (trade.Price > MaxPrice)
            {
                MaxPrice = trade.Price;
            }
        }

        private void UpdateMaxPrice(uint price)
        {
            if (price > MaxPrice)
            {
                MaxPrice = price;
            }
        }


        private void UpdateWAP(Trade trade)
        {
            volumePriceTotal += trade.Quantity * trade.Price;
            var weightedAveragePrice = volumePriceTotal / TotalVolume;
            WeightedAveragePrice = weightedAveragePrice;
        }

        private void UpdateWAP(uint qty, uint price)
        {
            volumePriceTotal += qty * price;
            var weightedAveragePrice = volumePriceTotal / TotalVolume;
            WeightedAveragePrice = weightedAveragePrice;
        }

        private void UpdateTotalVolume(Trade trade)
        {
            TotalVolume += trade.Quantity;
        }

        private void UpdateTotalVolume(uint quantity)
        {
            TotalVolume += quantity;
        }

        private void UpdateMaxTime(Trade trade)
        {
            var gap = trade.TimeStamp - lastTime;
            if (gap == trade.TimeStamp)
            {
                lastTime = trade.TimeStamp;
            }
            else if (gap > MaxTimeGap)
            {
                MaxTimeGap = gap;
                lastTime = trade.TimeStamp;
            }
        }

        private void UpdateMaxTime(ulong timestamp)
        {
            var gap = timestamp - lastTime;
            if (gap == timestamp)
            {
                lastTime = timestamp;
            }
            else if (gap > MaxTimeGap)
            {
                MaxTimeGap = gap;
                lastTime = timestamp;
            }
        }

        public override string ToString()
        {
            return $"{Symbol},{MaxTimeGap},{TotalVolume},{WeightedAveragePrice},{MaxPrice}";
        }
    }
}
