using System;
using System.Collections.Generic;
using System.Text;

namespace Pre.ReactorEvents.Core
{
    public class WarningService
    {
        //must follow signature of delegate
        public void HighTemperatureWarning(object sender, TemperatureEventArgs temperatureEventArgs)
        {
            Console.WriteLine($"{temperatureEventArgs.Temperature} detected at {temperatureEventArgs.TimeDetected}");
        }
    }
}
