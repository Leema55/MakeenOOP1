using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.HomeDevice.Interface
{
    internal interface IDevice
    {
        public void TurnOn() ;
        public void TurnOff () ;
        public void ShowStatus ();
    }
}
