using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostMon.Interfaces
{
    public interface IMapper<T>
    {
        ///// <summary>
        ///// maps a message to a specified domain object
        ///// </summary>
        ///// <param name="message"></param>
        ///// <returns>object of type T or null</returns>
        //public T? TryMap(string message);

        /// <summary>
        /// maps a message to a specified domain object, return true if successfully mapped false otherwise.
        /// </summary>
        /// <param name="message"></param>
        /// <returns>boolean/returns>
        public bool TryMap(string message, out T value);
    }
}
