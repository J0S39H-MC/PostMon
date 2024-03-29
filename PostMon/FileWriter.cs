using Serilog;
using System.Diagnostics;
using PostMon.Configuration;
using PostMon.Models;
using PostMon.CloudServices;

namespace PostMon
{
    internal class FileWriter
    {
        private readonly PostMonConfig config;        
        
        public FileWriter(PostMonConfig config) {
            this.config = config;            
        }

        public void Write(Dictionary<string, TradeSummaryRecord> recordCache) 
        {
            Dictionary<string, TradeSummaryRecord> summaryRecords = recordCache;
            string currentDts = DateTime.Now.ToString("yyyyMMddhhmmssff");
            string outputfileName = $"{currentDts}-{config.OutboundFileName}";
            string outputPath = Path.Combine(config.OutboundFilePath, outputfileName);
            FileInfo fileInfo = new FileInfo(outputPath);
            using (StreamWriter str = new StreamWriter(outputPath))
            {
                foreach (var item in summaryRecords.OrderBy(p => p.Key))
                {
                    str.WriteLine($"{item.Value.Symbol},{item.Value.MaxTimeGap},{item.Value.TotalVolume},{item.Value.WeightedAveragePrice},{item.Value.MaxPrice}");
                }
            }

            //if (!string.IsNullOrWhiteSpace(config.S3Bucket))
            //{
            //    Log.Information($"uploading {outputPath} to cloud storage {config.S3Bucket}");

            //    var uploadStart = Stopwatch.GetTimestamp();
            //    var isSuccess = await cloudStorageManager.Store(config.S3Bucket, $"{currentDts}-PostMonTradeAnalytics", outputPath);
            //    var uploadEnd = Stopwatch.GetTimestamp();

            //    Log.Information(isSuccess ? $"Successsfully uploaded file to {config.S3Bucket} in {Stopwatch.GetElapsedTime(uploadStart, uploadEnd).Milliseconds}ms" : $"Failed to upload file to {config.S3Bucket}");
            //}
        }
    }
}
