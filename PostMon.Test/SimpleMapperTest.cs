using PostMon.Mappers;
using PostMon.Models;
using PostMon.Schemas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostMon.Test
{
    [TestClass]
    public class SimpleMapperTest
    {
        private TestContext testContextInstance;
        public TestContext TestContext
        {
            get { return testContextInstance; }
            set { testContextInstance = value; }
        }

        public SimpleMapperTest() { }

        [TestMethod]
        public void TestSimpleMapper()
        {
            SimpleMapper simpleMapper = new SimpleMapper();            

            Assert.IsTrue(simpleMapper.TryMap("52924702,aaa,13,1136", out TradeRecord record));
            Assert.IsNotNull(record);
            Assert.AreEqual("aaa", record.symbol);
            Assert.AreEqual(52924702uL, record.timeStamp);
            Assert.AreEqual(13u, record.quantity);
            Assert.AreEqual(1136u, record.price);
        }

    }
}
