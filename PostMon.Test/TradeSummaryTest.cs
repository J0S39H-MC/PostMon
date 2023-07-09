using PostMon.EventHandlers;
using PostMon.Models;

namespace PostMon.Test
{
    [TestClass]
    public class TradeSummaryTest
    {

        private TestContext testContextInstance;
        public TestContext TestContext
        {
            get { return testContextInstance; }
            set { testContextInstance = value; }
        }


        [TestMethod]
        public void TestTradeSummaryRecordUpdatedCorrectly()
        {
            // AAB trades
            Trade trade4 = new Trade(52925641L, "aab", 31u, 907u);
            TradeSummaryRecord tradeSummary = new TradeSummaryRecord(trade4);
            
            Assert.AreEqual(907u, tradeSummary.MaxPrice);
            Assert.AreEqual(31ul, tradeSummary.TotalVolume);
            Assert.AreEqual(0ul, tradeSummary.MaxTimeGap);

            Trade trade5 = new Trade(52927350L, "aab", 29u, 724u);
            tradeSummary.UpdateTradeSummary(trade5);
            Assert.AreEqual(907u, tradeSummary.MaxPrice);
            Assert.AreEqual(60ul, tradeSummary.TotalVolume);
            Assert.AreEqual(1709ul, tradeSummary.MaxTimeGap);


            Trade trade6 = new Trade(52933453L, "aab", 9u, 756u);
            tradeSummary.UpdateTradeSummary(trade6);
            Assert.AreEqual(907u, tradeSummary.MaxPrice);
            Assert.AreEqual(69ul, tradeSummary.TotalVolume);
            Assert.AreEqual(6103ul, tradeSummary.MaxTimeGap);
        }

        [TestMethod]
        public void TestTradeSummaryEventHandler()
        {
            List<Trade> parsedTrades = new List<Trade>(10)
            {
                new Trade(52924702,"aaa", 13u, 1136u),
                new Trade(52924702,"aac", 20u, 477u),
                new Trade(52925641,"aab", 31u, 907u),
                new Trade(52927350,"aab", 29u, 724u),
                new Trade(52927783,"aac", 21u, 638u),
                new Trade(52930489,"aaa", 18u, 1222u),
                new Trade(52931654,"aaa", 9u, 1077u),
                new Trade(52933453,"aab", 9u, 756u),
            };

            // send parsed trades to handler 
            PostTradeEventHandler eventHandler = new PostTradeEventHandler();
            for (int sequence = 0; sequence < parsedTrades.Count; sequence++)
            {
                eventHandler.OnEvent(parsedTrades[sequence], sequence, true); 
            }


            TradeSummaryRecord tradeSummaryRecordAAA;
            TradeSummaryRecord tradeSummaryRecordAAB;
            TradeSummaryRecord tradeSummaryRecordAAC;
            
            Assert.IsTrue(eventHandler.TradeSummary.TryGetValue("aaa", out tradeSummaryRecordAAA));
            Assert.IsTrue(eventHandler.TradeSummary.TryGetValue("aab", out tradeSummaryRecordAAB));
            Assert.IsTrue(eventHandler.TradeSummary.TryGetValue("aac", out tradeSummaryRecordAAC));


            Assert.AreEqual("aaa,5787,40,1161,1222", tradeSummaryRecordAAA.ToString());
            Assert.AreEqual("aab,6103,69,810,907", tradeSummaryRecordAAB.ToString());
            Assert.AreEqual("aac,3081,41,559,638", tradeSummaryRecordAAC.ToString()); 
        }

        [TestMethod]
        public void TestVWAPCalculation ()
        {
            List<Trade> parsedTrades = new List<Trade>(10)
            {
                new Trade(52924702,"aaa", 20u, 18u),
                new Trade(52924702,"aaa", 5, 7u)
            };

            PostTradeEventHandler eventHandler = new PostTradeEventHandler();
            for (int sequenceNumber = 0; sequenceNumber < parsedTrades.Count; sequenceNumber++)
            {
                eventHandler.OnEvent(parsedTrades[sequenceNumber], sequenceNumber, true);
            }

            Assert.AreEqual(15u, eventHandler.TradeSummary["aaa"].WeightedAveragePrice);
        }
    }
}