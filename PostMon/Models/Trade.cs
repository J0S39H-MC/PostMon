namespace PostMon.Models
{
    // TODO this isn't really thread safe. 
    public sealed  class Trade
    {
        public Trade() { }

        public Trade(ulong timeStamp, string? symbol, uint quantity, uint price)
        {
            TimeStamp = timeStamp;
            Symbol = symbol;
            Quantity = quantity;
            Price = price;  
        }

        // always greater than 0
        public ulong TimeStamp { get; set; } // 8bytes

        public string? Symbol { get; set; }  

        // always greater than 0
        public uint Quantity { get; set; } // 4 bytes

        // always greater than 0
        public uint Price { get; set; }  // 4 bytes

        internal void Reset()
        {
            TimeStamp = default;
            Symbol = default;
            Quantity = default;
            Price = default;
        }

        public TradeRecord getTradeRecord() { 
            // todo fix this , should not be making a new allocation at every call.
             return new TradeRecord(TimeStamp, Symbol, Quantity, Price);
        }       
    }

    public sealed record TradeRecord(ulong timeStamp, string? symbol, uint quantity, uint price);    
}
