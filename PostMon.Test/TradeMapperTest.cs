using PostMon.Mappers;
using PostMon.Models;
using PostMon.Schemas;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PostMon.Test
{
    [TestClass]
    public class TradeMapperTest
    {
        private TestContext testContextInstance;
        public TestContext TestContext
        {
            get { return testContextInstance; }
            set { testContextInstance = value; }
        }

        public TradeMapperTest() { }

        [TestMethod]
        public void TestMapper()
        {
            TradeMapper tradeMapper = new TradeMapper(new InputFileSchema());
            //TradeRecord? record =  tradeMapper.TryMap("52924702,aaa,13,1136");

            Assert.IsTrue(tradeMapper.TryMap("52924702,aaa,13,1136", out TradeRecord record));
            Assert.IsNotNull(record);
            Assert.AreEqual("aaa", record.symbol);
            Assert.AreEqual(52924702uL, record.timeStamp);
            Assert.AreEqual(13u, record.quantity);
            Assert.AreEqual(1136u, record.price);
        }


        [TestMethod]
        public void TestMapperReturnsNullOnBadQtyField()
        {
            TradeMapper tradeMapper = new TradeMapper(new InputFileSchema());
            Assert.IsFalse(tradeMapper.TryMap("52924702,aaa,13.23,1136", out TradeRecord record));

            Assert.IsNull(record);
        }
    }
}