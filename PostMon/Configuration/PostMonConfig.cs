using PostMon.Interfaces;
using PostMon.Processors;

namespace PostMon.Configuration
{
    public class PostMonConfig : IValidConfiguration
    {
        public string InboundFilePath { get; set; }

        public string OutboundFilePath { get; set;}

        public int CacheSize { get; set; } = 1024;

        public string OutboundFileName { get; set; }

        public ProcessorType Processor { get; set; }

        public string? S3Bucket { get; set; }

        public PostMonConfig()
        {
            InboundFilePath = string.Empty;
            OutboundFilePath = string.Empty;
            OutboundFileName = string.Empty;            
        }

        public void Validate()
        {
            ValidateFile(InboundFilePath);

            ValidatePath(OutboundFilePath);

            if (CacheSize <= 0)
                CacheSize = 1024;

            if (string.IsNullOrWhiteSpace(OutboundFileName))
                OutboundFileName = "output.csv";
        }

        private void ValidateFile(string file)
        {
            if (!File.Exists(file))
                throw new FileNotFoundException($"{file} not found");
        }

        private void ValidatePath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));
            
            if (!Directory.Exists(filePath))
                throw new DirectoryNotFoundException($"filepath ${filePath} not found");
        }
    }
}