using PostMon.Interfaces;
using System.Collections.Concurrent;
using System.Reactive.Linq;

namespace PostMon.Services
{
    public class TradeFileDataService
    {
        private readonly string filePath;

        public TradeFileDataService(string filePath)
        {
            ValidatePath(filePath);
            this.filePath = filePath.Trim();
        }

        public void TryFillTradeDataCache(BlockingCollection<string> inputDataCache)
        {
            var reader = new StreamReader(filePath);
            
            if (inputDataCache == null)
                return;

            try
            {
                // todo change this to while true or tie it to the life cyle of the app.
                while (!reader.EndOfStream)
                {
                    string? line = null;
                    if ((line = reader.ReadLine()) != null)
                    {
                        // cache each record line.
                        // blocking collection will block when cache is full.
                        // this will prevent reading the entire file into memory.
                        //unparsedRecordCache.Add(line);
                        // todo read bytes instead of string. string is too expensive
                        inputDataCache.TryAdd(line);
                    }
                }
            }            
            finally
            {
                if (reader.EndOfStream)
                {
                    inputDataCache.CompleteAdding();
                    reader.Dispose();
                }
            }
        }


        public IEnumerable<string> StreamTradeData()
        {
            var reader = new StreamReader(filePath);

            try
            {
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();

                    yield return line == null ? string.Empty : line;
                }
            }
            finally
            {
                if (reader.EndOfStream)
                {                   
                    reader.Dispose();
                }
            }
        }

        public IObservable<string> GetObservableTradeData()
        {
            return Observable.Using(() => File.OpenText(filePath),
                                    stream => Observable.Generate(stream, state => !state.EndOfStream, state => state, state => state.ReadLine() ?? string.Empty));
        }  

        private static void ValidatePath(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));
            
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"filepath ${filePath} path not found");
        }
    }
}