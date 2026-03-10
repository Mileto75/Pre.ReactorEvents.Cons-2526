// See https://aka.ms/new-console-template for more information
using Pre.ReactorEvents.Core;

Console.WriteLine("Reactor simulator!");
TemperatureSensor temperatureSensor = new TemperatureSensor();
WarningService warningService = new WarningService();
//Link/couple the event and the event handler method
temperatureSensor.OnHighTemperature += warningService.HighTemperatureWarning;
Simulate(temperatureSensor);

void Simulate(TemperatureSensor temperatureSensor)
{
    for(int i = 0; i < 50; i++)
    {
        temperatureSensor.GenerateTemperature();
    }
}


