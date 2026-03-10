using System;
using System.Collections.Generic;
using System.Text;

namespace Pre.ReactorEvents.Core
{
    public class TemperatureEventArgs : EventArgs
    {
        public int Temperature { get; set; }
        public DateTime TimeDetected { get; set; }
    }
}
