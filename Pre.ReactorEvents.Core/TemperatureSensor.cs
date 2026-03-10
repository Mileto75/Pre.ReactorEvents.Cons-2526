using System;
using System.Collections.Generic;
using System.Text;

namespace Pre.ReactorEvents.Core
{
    //delegate
    public delegate void TemperatureEventHandler(object sender, TemperatureEventArgs temperatureEventArgs);

    public class TemperatureSensor
    {
        //event property
        public event TemperatureEventHandler? OnHighTemperature;
        
        public void GenerateTemperature()
        {
            var temp =  new Random().Next(20, 120);
            if(temp > 70)
            {
                OnHighTemperature?.Invoke(this, new TemperatureEventArgs { Temperature = temp,TimeDetected = DateTime.Now }); 
            }
        }
    }
}
