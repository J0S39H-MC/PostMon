using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostMon.Interfaces
{
    public interface IObservableDataService
    {
        /// <summary>
        /// Gets observable trade data from file
        /// </summary>
        /// <returns></returns>
        public IObservable<string> GetObservableTradeData();

        /// <summary>
        /// Gets observable trade data from file
        /// </summary>
        /// <param name="filePath">file path of data file</param>
        /// <returns></returns>
        public IObservable<string> GetObservableTradeData(string filePath);
    }
}
