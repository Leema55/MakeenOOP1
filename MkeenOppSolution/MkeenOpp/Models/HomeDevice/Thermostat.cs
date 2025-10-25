using MkeenOpp.Models.HomeDevice.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.HomeDevice
{
    internal class Thermostat : IDevice
    {
        private bool isOn = false;
        private double currentTemp;


        public Thermostat(double temp) 
        {
            this.currentTemp = temp;
        }
        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Thermostat is ON");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Thermostat is OFF");
        }

        public void ShowStatus()
        {
            string status = isOn ? "ON" : "OFF";
            Console.WriteLine($"Thermostat status: {status}, Temperature: {currentTemp}");
        }

    }
}
