using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostMon.Interfaces
{
    internal interface IValidConfiguration
    {
        /// <summary>
        /// Runs validation rules on configuration
        /// </summary>
        void Validate();
    }
}
