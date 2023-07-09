using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using PostMon.Configuration;

namespace PostMon.Test
{
    [TestClass]
    public class ConfigurationTest
    {
        private IConfigurationRoot configRoot;
                
        public TestContext TestContext { get; set; }
       
        public ConfigurationTest()
        {
        }


        [DeploymentItem("testsettings.yaml")]
        [TestMethod]
        public void TestReadConfigFile()
        {
            configRoot = new ConfigurationBuilder()
                                .SetBasePath(TestContext.TestDeploymentDir)
                                .AddYamlFile("testsettings.yaml")
                                .Build();

            PostMonConfig postmonConfig = new PostMonConfig();
            configRoot.GetSection("PostMon").Bind(postmonConfig);      

            Assert.AreEqual(postmonConfig.CacheSize, 65536);
            Assert.AreEqual(postmonConfig.OutboundFileName, "testOutput");
            Assert.AreEqual(postmonConfig.InboundFilePath, "~/home/tmp/input.csv");
            Assert.AreEqual(postmonConfig.OutboundFilePath, "~/home/tmp/output");
        }
    }
}
