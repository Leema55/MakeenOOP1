using MkeenOpp.Models.HomeDevice.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.HomeDevice
{
    internal class Cotroller
    {
        private IDevice device;

        public Cotroller(IDevice device)
        {
            this.device = device;
        }

        public void TurnOnDevice()
        {
            device.TurnOn();
        }

        public void TurnOffDevice()
        {
            device.TurnOff();
        }

        public void ShowDeviceStatus()
        {
            device.ShowStatus();
        }
    }
}
