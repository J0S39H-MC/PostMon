using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostMon.Interfaces
{
    public interface IProcessor
    {
        void Start();        

        void Shutdown();
        
        bool IsComplete { get; }
    }
}
