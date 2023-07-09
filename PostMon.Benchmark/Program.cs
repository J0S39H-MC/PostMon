using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using PostMon.Models;
using PostMon.Mappers;
using PostMon.Schemas;


// See https://aka.ms/new-console-template for more information
Console.WriteLine("Running benchmarks...");

var summary = BenchmarkRunner.Run<Benchmarker>();

//summary.Reports

Console.ReadLine();


[MemoryDiagnoser]
public class Benchmarker
{    
    private TradeMapper tradeMapper;
    private SimpleMapper simpleMapper;
    private static Random random = new Random();
    private const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private Dictionary<int, string> messageCache = new Dictionary<int, string>();

    [Params(1000, 10000)]
    public int Runs;
        

    [GlobalSetup]
    public void GlobalSetup()
    {
        //data = new int[N]; // executed once per each N value
        // creating the array of objects and then pass them to the method
        tradeMapper = new TradeMapper(new InputFileSchema());
        simpleMapper = new SimpleMapper();
        //for (int i = 0; i < Runs; i++)
        //{
        //    messageCache.Add(i, RandomString(3));
        //}
    }


    [Benchmark]
    public TradeRecord SimpleMapTrade()
    {
        // return tradeMapper.Map("52924702,aaa,13,1136");
        //return tradeMapper.Map(RandomString(3));
        //for (int i = 0; i < Runs; i++)
        //{
        //    return simpleMapper.Map("52924702,aaa,13,1136");
        //}
        return simpleMapper.TryMap("52924702,aaa,13,1136");
    }


    //[Benchmark]
    //public bool ExpressionMapTrade() 
    //{
    //   // return tradeMapper.Map("52924702,aaa,13,1136");
    //    //return tradeMapper.Map(RandomString(3));
    //    //for (int i = 0; i < Runs; i++)
    //    //{
    //    //    return tradeMapper.Map("52924702,aaa,13,1136");
    //    //}

    //    return tradeMapper.TryMap("52924702,aaa,13,1136", out TradeRecord record);
    //}

    public static string RandomString(int symbolLength)
    {
        long timestamp = random.NextInt64(1672582389, 1685369620);
        string symbol = new string(Enumerable.Repeat(chars, symbolLength)
            .Select(s => s[random.Next(s.Length)]).ToArray());
        int qty = random.Next(900);
        int price = random.Next(2000);
        return $"{timestamp},{symbol},{qty},{price}";
    }
}