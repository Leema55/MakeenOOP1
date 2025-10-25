using MkeenOpp.Models.HomeDevice.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.HomeDevice
{
    internal class Light : IDevice
    {
        private bool isOn = false;
        private int brightness;

        public Light(int brightness)
        {
            this.brightness = brightness;

        }

        public void TurnOn() 
        { 
            isOn = true;
            Console.WriteLine("Light is on");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Light is off");
        }

        public void ShowStatus() 
        {
            string status = isOn ? "ON" : "OFF";
            Console.WriteLine($"Ligt status : {status}, Brightness : {brightness}");
        }
    }
}
