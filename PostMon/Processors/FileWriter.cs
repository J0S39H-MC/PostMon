using Serilog;
using System.Diagnostics;
using PostMon.Configuration;
using PostMon.Models;
using PostMon.CloudServices;

namespace PostMon.Processors
{
    internal sealed class FileWriter
    {
        private readonly PostMonConfig config;

        public FileWriter(PostMonConfig config)
        {
            this.config = config;
        }

        public void Write(Dictionary<string, TradeSummaryRecord> recordCache)
        {
            Dictionary<string, TradeSummaryRecord> summaryRecords = recordCache;
            string currentDts = DateTime.Now.ToString("yyyyMMddhhmmssff");
            string outputfileName = $"{currentDts}-{config.OutboundFileName}";
            string outputFilePath = Path.Combine(config.OutboundFilePath, outputfileName);            
            using (StreamWriter str = new StreamWriter(outputFilePath))
            {
                foreach (var item in summaryRecords.OrderBy(p => p.Key))
                {
                    str.WriteLine($"{item.Value.Symbol},{item.Value.MaxTimeGap},{item.Value.TotalVolume},{item.Value.WeightedAveragePrice},{item.Value.MaxPrice}");
                }
            }
        }
    }
}
