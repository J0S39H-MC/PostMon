using PostMon.Interfaces;
using System.Collections.Concurrent;
using System.Reactive.Linq;

namespace PostMon.Services
{
    public class TradeFileDataService : IObservableDataService
    {
        private readonly string filePath;

        public TradeFileDataService(string filePath)
        {
            ValidatePath(filePath);
            this.filePath = filePath.Trim();
        }

        public IEnumerable<string> getTradeData() 
        {
            using (var reader = new StreamReader(filePath))
            {
                while (!reader.EndOfStream)
                {
                    string? line = null;                    
                    if ((line = reader.ReadLine()) != null)
                    {
                        yield return line;
                    }
                }

                yield return null;
            }                    
        }
        
        public IObservable<string> GetObservableTradeData()
        {            
            return Observable.Using(() => File.OpenText(filePath),
                                    stream => Observable.Generate(stream, state => !state.EndOfStream, state => state, state => state.ReadLine() ?? string.Empty));
        }

        public IObservable<string> GetObservableTradeData(string filePath)
        {
            throw new NotImplementedException();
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